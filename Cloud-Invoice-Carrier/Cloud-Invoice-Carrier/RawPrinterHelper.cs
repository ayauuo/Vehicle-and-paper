using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Text;

namespace Cloud_Invoice_Carrier;

/// <summary>將 RAW 位元組送到 Windows 印表機佇列（驅動需支援 TSPL 直通）。</summary>
internal static class RawPrinterHelper
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private class DocInfo
    {
        [MarshalAs(UnmanagedType.LPWStr)]
        public string DocName = "RAW";

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? OutputFile;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string DataType = "RAW";
    }

    [DllImport("winspool.Drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string? src, out IntPtr hPrinter, IntPtr pd);

    [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] DocInfo di);

    [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

    [DllImport("winspool.Drv", EntryPoint = "GetPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool GetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf, out int pcbNeeded);

    [DllImport("winspool.Drv", EntryPoint = "EnumJobsW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool EnumJobs(
        IntPtr hPrinter,
        uint firstJob,
        uint noJobs,
        uint level,
        IntPtr pJob,
        uint cbBuf,
        out uint pcbNeeded,
        out uint pcReturned);

    private const int PrinterAttributeWorkOffline = 0x00000400;

    private const int PrinterStatusError = 0x00000002;
    private const int PrinterStatusPaperJam = 0x00000008;
    private const int PrinterStatusPaperOut = 0x00000010;
    private const int PrinterStatusPaperProblem = 0x00000040;
    private const int PrinterStatusOffline = 0x00000080;
    private const int PrinterStatusNotAvailable = 0x00001000;
    private const int PrinterStatusNoToner = 0x00040000;
    private const int PrinterStatusUserIntervention = 0x00100000;
    private const int PrinterStatusDoorOpen = 0x00400000;

    private const int PrinterFaultStatusMask =
        PrinterStatusError
        | PrinterStatusPaperJam
        | PrinterStatusPaperOut
        | PrinterStatusPaperProblem
        | PrinterStatusOffline
        | PrinterStatusNotAvailable
        | PrinterStatusNoToner
        | PrinterStatusUserIntervention
        | PrinterStatusDoorOpen;

    private const int JobStatusPaused = 0x00000001;
    private const int JobStatusError = 0x00000002;
    private const int JobStatusDeleting = 0x00000004;
    private const int JobStatusSpooling = 0x00000008;
    private const int JobStatusPrinting = 0x00000010;
    private const int JobStatusOffline = 0x00000020;
    private const int JobStatusPaperOut = 0x00000040;
    private const int JobStatusPrinted = 0x00000080;
    private const int JobStatusDeleted = 0x00000100;
    private const int JobStatusBlockedDevQ = 0x00000200;
    private const int JobStatusUserIntervention = 0x00000400;
    private const int JobStatusComplete = 0x00001000;

    private const int JobFaultMask =
        JobStatusPaused
        | JobStatusError
        | JobStatusOffline
        | JobStatusPaperOut
        | JobStatusBlockedDevQ
        | JobStatusUserIntervention;

    private const int JobInProgressOrDoneMask =
        JobStatusSpooling
        | JobStatusPrinting
        | JobStatusPrinted
        | JobStatusComplete
        | JobStatusDeleting
        | JobStatusDeleted;

    [StructLayout(LayoutKind.Sequential)]
    private struct PrinterInfo6
    {
        public int Status;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PrinterInfo2
    {
        public IntPtr pServerName;
        public IntPtr pPrinterName;
        public IntPtr pShareName;
        public IntPtr pPortName;
        public IntPtr pDriverName;
        public IntPtr pComment;
        public IntPtr pLocation;
        public IntPtr pDevMode;
        public IntPtr pSepFile;
        public IntPtr pPrintProcessor;
        public IntPtr pDatatype;
        public IntPtr pParameters;
        public IntPtr pSecurityDescriptor;
        public int Attributes;
        public int Priority;
        public int DefaultPriority;
        public int StartTime;
        public int UntilTime;
        public int Status;
        public int cJobs;
        public int AveragePPM;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemTime
    {
        public short Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JobInfo1
    {
        public int JobId;
        public IntPtr pPrinterName;
        public IntPtr pMachineName;
        public IntPtr pUserName;
        public IntPtr pDocument;
        public IntPtr pDatatype;
        public IntPtr pStatus;
        public int Status;
        public int Priority;
        public int Position;
        public int TotalPages;
        public int PagesPrinted;
        public SystemTime Submitted;
    }

    public readonly record struct TscQueueCheck(bool IsFault, string Reason, bool StillPrinting = false);

    /// <summary>
    /// 檢查 TSC 的 Windows 列印佇列：找不到／沒連上印表機，或佇列文件卡住、錯誤、離線，即為故障。
    /// </summary>
    public static TscQueueCheck CheckTscQueue(string printerName)
    {
        if (string.IsNullOrWhiteSpace(printerName))
            return new TscQueueCheck(true, "未設定 TSC 印表機名稱");

        if (!IsPrinterInstalled(printerName))
            return new TscQueueCheck(true, $"系統找不到印表機「{printerName}」（沒有接到 TSC）");

        if (!OpenPrinter(printerName, out var hPrinter, IntPtr.Zero))
        {
            var err = Marshal.GetLastWin32Error();
            return new TscQueueCheck(true, $"無法開啟印表機「{printerName}」（Win32={err}，沒有接到 TSC）");
        }

        try
        {
            var info2 = TryGetPrinterInfo2(hPrinter);
            var status = info2?.Status ?? TryGetPrinterStatus(hPrinter);
            var workOffline = info2 is { } i2 && (i2.Attributes & PrinterAttributeWorkOffline) != 0;
            var jobCount = info2?.cJobs ?? -1;

            if (workOffline || (status & PrinterFaultStatusMask) != 0)
            {
                return new TscQueueCheck(
                    true,
                    $"印表機「{printerName}」離線或硬體故障（status=0x{status:X}, workOffline={workOffline}, jobs={jobCount}）");
            }

            var jobs = EnumerateJobs(hPrinter);
            if (jobs.Count == 0)
                return new TscQueueCheck(false, $"印表機「{printerName}」已連線，佇列沒有卡住的文件（status=0x{status:X}）");

            QueueJob? stillPrintingJob = null;
            foreach (var job in jobs)
            {
                if ((job.Status & JobFaultMask) != 0 || (job.Status & JobInProgressOrDoneMask) == 0)
                {
                    return new TscQueueCheck(
                        true,
                        $"佇列文件未順利列印：#{job.JobId}「{job.Document}」status=0x{job.Status:X} {DescribeJobStatus(job.Status)}");
                }

                if (IsJobStillPrinting(job.Status))
                    stillPrintingJob = job;
            }

            if (stillPrintingJob is { } printing)
            {
                return new TscQueueCheck(
                    false,
                    $"佇列仍在列印：#{printing.JobId}「{printing.Document}」status=0x{printing.Status:X} {DescribeJobStatus(printing.Status)}",
                    StillPrinting: true);
            }

            return new TscQueueCheck(
                false,
                $"印表機「{printerName}」佇列 {jobs.Count} 筆文件已完成（status=0x{status:X}）");
        }
        finally
        {
            ClosePrinter(hPrinter);
        }
    }

    public static bool IsInFault(string printerName) => CheckTscQueue(printerName).IsFault;

    private static bool IsPrinterInstalled(string printerName)
    {
        foreach (string installed in PrinterSettings.InstalledPrinters)
        {
            if (string.Equals(installed, printerName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static int TryGetPrinterStatus(IntPtr hPrinter)
    {
        GetPrinter(hPrinter, 6, IntPtr.Zero, 0, out var needed);
        if (needed <= 0)
            return 0;

        var buf = Marshal.AllocHGlobal(needed);
        try
        {
            if (!GetPrinter(hPrinter, 6, buf, needed, out _))
                return 0;
            return Marshal.PtrToStructure<PrinterInfo6>(buf).Status;
        }
        finally
        {
            Marshal.FreeHGlobal(buf);
        }
    }

    private static PrinterInfo2? TryGetPrinterInfo2(IntPtr hPrinter)
    {
        GetPrinter(hPrinter, 2, IntPtr.Zero, 0, out var needed);
        if (needed <= 0)
            return null;

        var buf = Marshal.AllocHGlobal(needed);
        try
        {
            if (!GetPrinter(hPrinter, 2, buf, needed, out _))
                return null;
            return Marshal.PtrToStructure<PrinterInfo2>(buf);
        }
        finally
        {
            Marshal.FreeHGlobal(buf);
        }
    }

    private static bool IsJobStillPrinting(int status)
    {
        if ((status & (JobStatusPrinted | JobStatusComplete | JobStatusDeleting | JobStatusDeleted)) != 0)
            return false;

        return (status & (JobStatusPrinting | JobStatusSpooling)) != 0;
    }

    private readonly record struct QueueJob(int JobId, string Document, int Status);

    private static List<QueueJob> EnumerateJobs(IntPtr hPrinter)
    {
        var jobs = new List<QueueJob>();
        EnumJobs(hPrinter, 0, uint.MaxValue, 1, IntPtr.Zero, 0, out var needed, out _);
        if (needed == 0)
            return jobs;

        var buf = Marshal.AllocHGlobal((int)needed);
        try
        {
            if (!EnumJobs(hPrinter, 0, uint.MaxValue, 1, buf, needed, out _, out var returned) || returned == 0)
                return jobs;

            var stride = Marshal.SizeOf<JobInfo1>();
            for (uint i = 0; i < returned; i++)
            {
                var job = Marshal.PtrToStructure<JobInfo1>(buf + (int)(i * stride));
                var document = Marshal.PtrToStringUni(job.pDocument) ?? "(未命名)";
                jobs.Add(new QueueJob(job.JobId, document, job.Status));
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buf);
        }

        return jobs;
    }

    private static string DescribeJobStatus(int status)
    {
        var parts = new List<string>();
        if ((status & JobStatusPaused) != 0) parts.Add("已暫停");
        if ((status & JobStatusError) != 0) parts.Add("錯誤");
        if ((status & JobStatusOffline) != 0) parts.Add("離線");
        if ((status & JobStatusPaperOut) != 0) parts.Add("缺紙");
        if ((status & JobStatusBlockedDevQ) != 0) parts.Add("佇列封鎖");
        if ((status & JobStatusUserIntervention) != 0) parts.Add("需人工介入");
        if ((status & JobStatusSpooling) != 0) parts.Add("正在緩衝");
        if ((status & JobStatusPrinting) != 0) parts.Add("正在列印");
        if ((status & JobStatusPrinted) != 0) parts.Add("已列印");
        if ((status & JobStatusComplete) != 0) parts.Add("已完成");
        return parts.Count == 0 ? "未開始列印" : string.Join("、", parts);
    }

    public static void SendBytes(string printerName, byte[] data, string documentName = "TSPL")
    {
        if (!OpenPrinter(printerName, out var hPrinter, IntPtr.Zero))
        {
            var installed = string.Join("、", PrinterSettings.InstalledPrinters.Cast<string>());
            var hint = string.IsNullOrWhiteSpace(installed)
                ? "（系統目前沒有任何印表機佇列，請先安裝 TSC 驅動）"
                : "（系統已安裝：" + installed + "）";
            throw new IOException(
                "OpenPrinter 失敗：" + printerName +
                "（請確認「印表機與掃描器」名稱與 .env 的 TSC_WINDOWS_PRINTER_NAME 一致）" + hint + "。");
        }

        try
        {
            var di = new DocInfo { DocName = documentName, DataType = "RAW" };
            if (!StartDocPrinter(hPrinter, 1, di))
                throw new IOException("StartDocPrinter 失敗。");

            try
            {
                if (!StartPagePrinter(hPrinter))
                    throw new IOException("StartPagePrinter 失敗。");

                try
                {
                    var buf = data;
                    var pinned = GCHandle.Alloc(buf, GCHandleType.Pinned);
                    try
                    {
                        var ptr = pinned.AddrOfPinnedObject();
                        if (!WritePrinter(hPrinter, ptr, buf.Length, out var written) || written != buf.Length)
                            throw new IOException("WritePrinter 失敗或長度不符。");
                    }
                    finally
                    {
                        pinned.Free();
                    }
                }
                finally
                {
                    EndPagePrinter(hPrinter);
                }
            }
            finally
            {
                EndDocPrinter(hPrinter);
            }
        }
        finally
        {
            ClosePrinter(hPrinter);
        }
    }

    public static void SendUtf8Text(string printerName, string tsplCommandsUtf8, string documentName = "TSPL")
    {
        SendBytes(printerName, Encoding.UTF8.GetBytes(tsplCommandsUtf8), documentName);
    }
}

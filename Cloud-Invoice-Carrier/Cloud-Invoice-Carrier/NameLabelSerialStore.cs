using System.Globalization;

namespace Cloud_Invoice_Carrier;

/// <summary>
/// 載具連帶姓名貼用的遞增序號（000、001…），持久化於 exe 旁 report/name_label_serial.txt。
/// </summary>
internal static class NameLabelSerialStore
{
    private const string ReportFolderName = "report";
    private const string CounterFileName = "name_label_serial.txt";
    private static readonly object Lock = new();

    public static string GetNextFormatted(int digits = 3)
    {
        digits = Math.Clamp(digits, 1, 10);
        lock (Lock)
        {
            var reportDir = Path.Combine(AppPaths.ExeDirectory, ReportFolderName);
            Directory.CreateDirectory(reportDir);
            var path = Path.Combine(reportDir, CounterFileName);

            var current = 0;
            if (File.Exists(path))
            {
                var raw = File.ReadAllText(path).Trim();
                if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0)
                    current = parsed;
            }

            var formatted = current.ToString($"D{digits}", CultureInfo.InvariantCulture);
            File.WriteAllText(path, (current + 1).ToString(CultureInfo.InvariantCulture));
            return formatted;
        }
    }
}

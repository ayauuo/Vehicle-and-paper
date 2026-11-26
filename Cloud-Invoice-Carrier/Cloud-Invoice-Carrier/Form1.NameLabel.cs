namespace Cloud_Invoice_Carrier;

public partial class Form1
{
    private const string CompanionVoucherTitle = "【進擊的巨人】\n載具卡-配件兌換卷";

    private static readonly string[] CompanionVoucherBodyLines =
    [
        "本券為載具卡配件領取憑證。",
        "憑券可與木棉花工作人員",
        "兌換吊飾及保護套乙組。",
        "本活動贈品僅限當天現場領取，",
        "逾期失效，恕不補發、寄送、",
        "折現或更換其他商品。",
        "本券經兌換後由工作人員回收。",
    ];

    private void PrintCompanionVoucherToTsc(string serial)
    {
        serial = (serial ?? string.Empty).Trim();
        if (serial.Length == 0)
            throw new InvalidOperationException("連帶兌換券兌換碼不可為空白。");

        var now = DateTime.Now;
        var codeLine = $"兌換碼 {serial}";
        var dateLine = $"日期{now:yyyy/MM/dd}時間{now:HH:mm}";
        var footer = $"{codeLine}\n{dateLine}";

        var opts = AppEnvConfig.BuildCompanionNameLabelLayout();
        var saveStamp = NameLabelPrintSave.BeginSessionIfEnabled();
        if (saveStamp != null)
        {
            var fullText = string.Join('\n', new[] { CompanionVoucherTitle }
                .Concat(CompanionVoucherBodyLines)
                .Append(codeLine)
                .Append(dateLine));
            NameLabelPrintSave.SaveText(saveStamp, fullText, "companion-voucher");
        }

        TscTsplNameStickerPrinter.PrintCompanionVoucher(
            CompanionVoucherTitle,
            CompanionVoucherBodyLines,
            footer,
            AppEnvConfig.TscWindowsPrinterName,
            AppEnvConfig.TscDpi,
            opts.LabelWidthMm,
            opts.LabelHeightMm,
            AppEnvConfig.LabelGapMm,
            opts.GridHeightMm,
            opts.LayoutScale,
            opts.BitmapFontFamily,
            opts.Rotate180,
            AppEnvConfig.TscSpeed,
            AppEnvConfig.TscDensity,
            AppEnvConfig.TscCodePage,
            AppEnvConfig.TscCharSet,
            AppEnvConfig.BitmapThreshold,
            AppEnvConfig.BitmapBoldPx,
            AppEnvConfig.DebugSaveBitmap,
            AppEnvConfig.DebugBitmapPath,
            AppEnvConfig.TscCutAfterPrint,
            opts.PaperSensorMode,
            AppEnvConfig.TscBlackMarkMm,
            opts.BlackMarkPostFeedSteps,
            opts.CutFeedBeforeCutSteps,
            saveStamp,
            "companion-voucher");
    }

    private void PrintNameLabelToTsc(
        string text,
        NameLabelLayoutOptions? layout = null,
        string? fontFamilyOverride = null,
        string saveFilePrefix = "name-label")
    {
        var t = (text ?? string.Empty).Trim();
        if (t.Length == 0)
            throw new InvalidOperationException("姓名貼列印內容不可為空白。");

        layout ??= AppEnvConfig.BuildStandardNameLabelLayout();
        var opts = layout.Value;

        var fontFamily = string.IsNullOrWhiteSpace(fontFamilyOverride)
            ? opts.BitmapFontFamily
            : fontFamilyOverride.Trim();

        var saveStamp = NameLabelPrintSave.BeginSessionIfEnabled();
        if (saveStamp != null)
            NameLabelPrintSave.SaveText(saveStamp, t, saveFilePrefix);

        TscTsplNameStickerPrinter.Print(
            t,
            AppEnvConfig.TscWindowsPrinterName,
            AppEnvConfig.TscDpi,
            opts.LabelWidthMm,
            opts.LabelHeightMm,
            AppEnvConfig.LabelGapMm,
            opts.Columns,
            opts.Rows,
            opts.ColumnGapMm,
            opts.RowGapMm,
            opts.GridHeightMm,
            opts.LayoutScale,
            opts.CharSpacingPx,
            opts.FirstColumnOffsetXPx,
            opts.ColumnOffsetsXPx,
            opts.PrintMode,
            opts.TsplFont,
            fontFamily,
            opts.Rotate180,
            AppEnvConfig.TscSpeed,
            AppEnvConfig.TscDensity,
            AppEnvConfig.TscCodePage,
            AppEnvConfig.TscCharSet,
            AppEnvConfig.BitmapThreshold,
            AppEnvConfig.BitmapBoldPx,
            AppEnvConfig.DebugSaveBitmap,
            AppEnvConfig.DebugBitmapPath,
            AppEnvConfig.TscCutAfterPrint,
            opts.PaperSensorMode,
            AppEnvConfig.TscBlackMarkMm,
            opts.BlackMarkPostFeedSteps,
            opts.CutFeedBeforeCutSteps,
            saveStamp,
            saveFilePrefix);
    }

    private void TryPrintCompanionNameLabel(bool requested)
    {
        if (!requested || !AppEnvConfig.CarrierAutoNameLabelEnabled)
            return;
        if (AppEnvConfig.Mode != AppEnvConfig.AppMode.Carrier)
            return;

        try
        {
            var serial = NameLabelSerialStore.GetNextFormatted(AppEnvConfig.CarrierNameLabelSerialDigits);
            PrintCompanionVoucherToTsc(serial);
            ScheduleLabelPrinterFaultCheck();

            var nameLabelCode = $"兌換碼 {serial}";
            var dbErr = CarrierRecordStore.UpdateLatestRecordNameLabelCode(nameLabelCode);
            if (dbErr != null)
                System.Diagnostics.Debug.WriteLine($"姓名貼編碼寫入資料庫失敗：{dbErr}");
        }
        catch (Exception ex)
        {
            ShowLabelPrinterFault(ex);
        }
    }

    private const int LabelPrinterFaultCheckDelayMs = 1000;
    private const int LabelPrinterStillPrintingTimeoutMs = 5000;
    private int _labelPrinterFaultCheckGeneration;

    private void ShowLabelPrinterFault(Exception ex)
    {
        AppendPrintDebug("TSC 標籤機送印失敗，1 秒後檢查佇列：" + ex);
        System.Diagnostics.Debug.WriteLine($"TSC 標籤機送印失敗：{ex}");
        ScheduleLabelPrinterFaultCheck(forceFault: true);
    }

    /// <summary>
    /// 送印後 1 秒先檢查佇列；若仍顯示正在列印，等到滿 5 秒還沒結束就視為故障。
    /// </summary>
    private void ScheduleLabelPrinterFaultCheck(bool forceFault = false)
    {
        if (IsDisposed)
            return;

        var printerName = AppEnvConfig.TscWindowsPrinterName;
        var generation = Interlocked.Increment(ref _labelPrinterFaultCheckGeneration);

        _ = Task.Run(async () =>
        {
            try
            {
                var startedAt = Environment.TickCount64;
                await Task.Delay(LabelPrinterFaultCheckDelayMs);
                if (generation != Volatile.Read(ref _labelPrinterFaultCheckGeneration) || IsDisposed)
                    return;

                var check = RawPrinterHelper.CheckTscQueue(printerName);
                var shouldShow = check.IsFault || forceFault;
                AppendPrintDebug(
                    $"TSC 佇列檢查（1秒）：{check.Reason}；forceFault={forceFault}, stillPrinting={check.StillPrinting}, show={shouldShow}");

                if (!shouldShow && check.StillPrinting)
                {
                    var remainingMs = LabelPrinterStillPrintingTimeoutMs
                        - (int)(Environment.TickCount64 - startedAt);
                    if (remainingMs > 0)
                        await Task.Delay(remainingMs);

                    if (generation != Volatile.Read(ref _labelPrinterFaultCheckGeneration) || IsDisposed)
                        return;

                    check = RawPrinterHelper.CheckTscQueue(printerName);
                    shouldShow = check.IsFault || check.StillPrinting;
                    AppendPrintDebug(
                        $"TSC 佇列檢查（5秒）：{check.Reason}；stillPrinting={check.StillPrinting}, show={shouldShow}");
                }

                if (!shouldShow)
                    return;

                BeginInvoke(() =>
                {
                    if (generation != _labelPrinterFaultCheckGeneration || IsDisposed)
                        return;
                    ShowLabelPrinterFaultDialog();
                });
            }
            catch (Exception ex)
            {
                AppendPrintDebug("TSC 標籤機延遲檢查失敗：" + ex);
            }
        });
    }

    private void ShowLabelPrinterFaultDialog()
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        var wasTopMost = TopMost;
        TopMost = false;
        try
        {
            LabelPrinterFaultDialog.Show(this);
        }
        finally
        {
            TopMost = wasTopMost;
        }
    }
}

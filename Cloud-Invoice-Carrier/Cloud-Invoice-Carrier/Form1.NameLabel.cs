namespace Cloud_Invoice_Carrier;

public partial class Form1
{
    private const string CompanionVoucherTitle = "【進擊的巨人載具卡-活動贈品兌換券】";

    private static readonly string[] CompanionVoucherBodyLines =
    [
        "本券為漫博活動贈品領取憑證。",
        "憑券可於2026/7/23～2026/7/27漫畫博覽會期間",
        "木棉花機台區與木棉花工作人員兌換吊飾及保護套乙組。",
        "本活動贈品僅限展期內現場領取，展期結束後失效，",
        "恕不補發、寄送、折現或更換其他商品。",
        "本券經兌換後由工作人員回收。",
    ];

    private void PrintCompanionVoucherToTsc(string serialLine)
    {
        var serial = (serialLine ?? string.Empty).Trim();
        if (serial.Length == 0)
            throw new InvalidOperationException("連帶兌換券編號不可為空白。");

        var opts = AppEnvConfig.BuildCompanionNameLabelLayout();
        var saveStamp = NameLabelPrintSave.BeginSessionIfEnabled();
        if (saveStamp != null)
        {
            var fullText = string.Join('\n', new[] { CompanionVoucherTitle }
                .Concat(CompanionVoucherBodyLines)
                .Append(serial));
            NameLabelPrintSave.SaveText(saveStamp, fullText, "companion-voucher");
        }

        TscTsplNameStickerPrinter.PrintCompanionVoucher(
            CompanionVoucherTitle,
            CompanionVoucherBodyLines,
            serial,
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
            var serialLine = $"編號{serial}";
            PrintCompanionVoucherToTsc(serialLine);

            var nameLabelCode = serialLine;
            var dbErr = CarrierRecordStore.UpdateLatestRecordNameLabelCode(nameLabelCode);
            if (dbErr != null)
                System.Diagnostics.Debug.WriteLine($"姓名貼編碼寫入資料庫失敗：{dbErr}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "載具已送印，但連帶姓名貼列印失敗：\n" + ex.Message,
                "姓名貼列印失敗",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}

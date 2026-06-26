namespace Cloud_Invoice_Carrier;

public partial class Form1
{
    private void PrintCompanionNameLabelToTsc(string topLine, string bottomLine)
    {
        var top = (topLine ?? string.Empty).Trim();
        var bottom = (bottomLine ?? string.Empty).Trim();
        if (top.Length == 0 && bottom.Length == 0)
            throw new InvalidOperationException("連帶姓名貼列印內容不可為空白。");

        var opts = AppEnvConfig.BuildCompanionNameLabelLayout();
        var saveStamp = NameLabelPrintSave.BeginSessionIfEnabled();
        if (saveStamp != null)
            NameLabelPrintSave.SaveText(saveStamp, string.IsNullOrEmpty(top) ? bottom : $"{top}\n{bottom}", "companion-name-label");

        TscTsplNameStickerPrinter.PrintCompanionTwoLine(
            top,
            bottom,
            AppEnvConfig.TscWindowsPrinterName,
            AppEnvConfig.TscDpi,
            opts.LabelWidthMm,
            opts.LabelHeightMm,
            AppEnvConfig.LabelGapMm,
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
            "companion-name-label");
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
            var prefix = (AppEnvConfig.CarrierNameLabelPrefix ?? string.Empty).Trim();
            PrintCompanionNameLabelToTsc(prefix, serial);

            var nameLabelCode = string.IsNullOrEmpty(prefix) ? serial : $"{prefix} {serial}";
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

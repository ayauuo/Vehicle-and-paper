using System.Drawing.Drawing2D;
using System.Text;
using System.IO;

namespace Cloud_Invoice_Carrier;

/// <summary>姓名貼 TSPL 送印：英文優先 TEXT，中文自動回退 BITMAP。</summary>
internal static class TscTsplNameStickerPrinter
{
    static TscTsplNameStickerPrinter()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static void Print(
        string text,
        string windowsPrinterName,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        int columns,
        int rows,
        double columnGapMm,
        double rowGapMm,
        double gridHeightMm,
        double layoutScale,
        int charSpacingPx,
        int firstColumnOffsetXPx,
        IReadOnlyList<int> columnOffsetsXPx,
        AppEnvConfig.NameLabelPrintMode printMode,
        string tsplFontName,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        string? saveFileStamp = null,
        string saveFilePrefix = "name-label")
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("列印內容不可為空白。", nameof(text));

        var encoding = ResolveTsplEncoding(codePage, charSet);
        var savePrintImage = !string.IsNullOrWhiteSpace(saveFileStamp);
        var payload = BuildTsplPayload(
            text, dpi, widthMm, heightMm, gapMm, columns, rows, columnGapMm, rowGapMm, gridHeightMm, layoutScale, charSpacingPx, firstColumnOffsetXPx, columnOffsetsXPx,
            printMode, tsplFontName, bitmapFontFamily, rotate180, speed, density, codePage, charSet, bitmapThreshold, bitmapBoldPx, debugSaveBitmap, debugBitmapPath, cutAfterPrint, paperSensorMode, blackMarkMm, blackMarkPostFeedSteps, cutFeedBeforeCutSteps, savePrintImage, saveFileStamp, saveFilePrefix, encoding);
        RawPrinterHelper.SendBytes(windowsPrinterName, payload, "NameSticker");
    }

    /// <summary>載具連帶姓名貼：第一行置中顯示前綴，第二行置中顯示編碼（獨立縮放，避免中文被裁切）。</summary>
    public static void PrintCompanionTwoLine(
        string topLine,
        string bottomLine,
        string windowsPrinterName,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        double layoutScale,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        string? saveFileStamp = null,
        string saveFilePrefix = "companion-name-label")
    {
        topLine = (topLine ?? string.Empty).Trim();
        bottomLine = (bottomLine ?? string.Empty).Trim();
        if (topLine.Length == 0 && bottomLine.Length == 0)
            throw new ArgumentException("連帶姓名貼列印內容不可為空白。");

        var encoding = ResolveTsplEncoding(codePage, charSet);
        var savePrintImage = !string.IsNullOrWhiteSpace(saveFileStamp);
        var payload = BuildCompanionTwoLineTsplPayload(
            topLine,
            bottomLine,
            dpi,
            widthMm,
            heightMm,
            gapMm,
            layoutScale,
            bitmapFontFamily,
            rotate180,
            speed,
            density,
            codePage,
            charSet,
            bitmapThreshold,
            bitmapBoldPx,
            debugSaveBitmap,
            debugBitmapPath,
            cutAfterPrint,
            paperSensorMode,
            blackMarkMm,
            blackMarkPostFeedSteps,
            cutFeedBeforeCutSteps,
            savePrintImage,
            saveFileStamp,
            saveFilePrefix,
            encoding);

        SaveTsplDebugIfEnabled("companion-name-label", payload, encoding);
        RawPrinterHelper.SendBytes(windowsPrinterName, payload, "CompanionNameLabel");
    }

    /// <summary>載具連帶兌換券：標題、多行說明、底部編號（各段獨立縮放）。</summary>
    public static void PrintCompanionVoucher(
        string title,
        IReadOnlyList<string> bodyLines,
        string serialLine,
        string windowsPrinterName,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        double gridHeightMm,
        double layoutScale,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        string? saveFileStamp = null,
        string saveFilePrefix = "companion-voucher")
    {
        title = (title ?? string.Empty).Trim();
        serialLine = (serialLine ?? string.Empty).Trim();
        var body = (bodyLines ?? Array.Empty<string>())
            .Select(line => (line ?? string.Empty).Trim())
            .Where(line => line.Length > 0)
            .ToList();

        if (title.Length == 0 && body.Count == 0 && serialLine.Length == 0)
            throw new ArgumentException("連帶兌換券列印內容不可為空白。");

        var encoding = ResolveTsplEncoding(codePage, charSet);
        var savePrintImage = !string.IsNullOrWhiteSpace(saveFileStamp);
        var payload = BuildCompanionVoucherTsplPayload(
            title,
            body,
            serialLine,
            dpi,
            widthMm,
            heightMm,
            gapMm,
            gridHeightMm,
            layoutScale,
            bitmapFontFamily,
            rotate180,
            speed,
            density,
            codePage,
            charSet,
            bitmapThreshold,
            bitmapBoldPx,
            debugSaveBitmap,
            debugBitmapPath,
            cutAfterPrint,
            paperSensorMode,
            blackMarkMm,
            blackMarkPostFeedSteps,
            cutFeedBeforeCutSteps,
            savePrintImage,
            saveFileStamp,
            saveFilePrefix,
            encoding);

        SaveTsplDebugIfEnabled("companion-voucher", payload, encoding);
        RawPrinterHelper.SendBytes(windowsPrinterName, payload, "CompanionVoucher");
    }

    private static byte[] BuildCompanionVoucherTsplPayload(
        string title,
        IReadOnlyList<string> bodyLines,
        string serialLine,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        double gridHeightMm,
        double layoutScale,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        bool savePrintImage,
        string? saveFileStamp,
        string saveFilePrefix,
        Encoding encoding)
    {
        var wDots = Math.Max(32, (int)Math.Round(widthMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var fontBudgetMm = gridHeightMm > 0 ? gridHeightMm : (heightMm > 0 ? heightMm : 40);
        var fontBudgetDots = Math.Max(32, (int)Math.Round(fontBudgetMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        using var rendered = RenderCompanionVoucherBitmap(title, bodyLines, serialLine, wDots, fontBudgetDots, dpi, layoutScale, bitmapFontFamily, rotate180);
        using var bmp = CropCompanionBitmapToInk(rendered, dpi, bitmapThreshold);
        var actualHeightMm = bmp.Height / (double)dpi * 25.4;

        var ms = new MemoryStream(capacity: 65536);
        void WriteCmd(string cmd)
        {
            var cmdBytes = encoding.GetBytes(cmd);
            ms.Write(cmdBytes, 0, cmdBytes.Length);
        }

        WriteCmd(FormattableString.Invariant($"SIZE {widthMm:0.###} mm,{actualHeightMm:0.###} mm\r\n"));
        switch (paperSensorMode)
        {
            case AppEnvConfig.PaperSensorMode.BlackMark:
                WriteCmd(FormattableString.Invariant($"BLINE {Math.Max(0, blackMarkMm):0.###} mm,0 mm\r\n"));
                break;
            case AppEnvConfig.PaperSensorMode.Continuous:
                WriteCmd("GAP 0 mm,0 mm\r\n");
                break;
            default:
                WriteCmd(FormattableString.Invariant($"GAP {gapMm:0.###} mm,0 mm\r\n"));
                break;
        }
        if (speed > 0)
            WriteCmd(FormattableString.Invariant($"SPEED {speed}\r\n"));
        if (density > 0)
            WriteCmd(FormattableString.Invariant($"DENSITY {density}\r\n"));
        if (!string.IsNullOrWhiteSpace(codePage))
            WriteCmd($"CODEPAGE {codePage.Trim()}\r\n");
        if (!string.IsNullOrWhiteSpace(charSet))
            WriteCmd($"SET CHARSET {charSet.Trim()}\r\n");
        WriteCmd("DIRECTION 1\r\n");
        var refY = AppEnvConfig.ResolveCompanionReferenceYDots();
        WriteCmd(refY == 0 ? "REFERENCE 0,0\r\n" : FormattableString.Invariant($"REFERENCE 0,{refY}\r\n"));
        WriteRibbonSetup(WriteCmd);
        WriteCutModeSetup(WriteCmd, cutAfterPrint);
        WriteCmd("CLS\r\n");

        var widthBytes = bmp.Width / 8;
        if (debugSaveBitmap)
            SaveBitmapForDebug(bmp, debugBitmapPath);
        if (savePrintImage)
            NameLabelPrintSave.SaveBitmap(saveFileStamp, bmp, saveFilePrefix);

        var bitmapData = ToTscBitmapData(bmp, bitmapThreshold, bitmapBoldPx);
        WriteCmd($"BITMAP 0,0,{widthBytes},{bmp.Height},0,");
        ms.Write(bitmapData, 0, bitmapData.Length);
        WriteCmd("\r\n");
        AppendPrintFeedThenCut(
            WriteCmd,
            cutAfterPrint,
            paperSensorMode,
            blackMarkPostFeedSteps,
            cutFeedBeforeCutSteps,
            labelHeightMm: actualHeightMm,
            companionContinuousFeed: paperSensorMode == AppEnvConfig.PaperSensorMode.Continuous);
        return ms.ToArray();
    }

    private static byte[] BuildCompanionTwoLineTsplPayload(
        string topLine,
        string bottomLine,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        double layoutScale,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        bool savePrintImage,
        string? saveFileStamp,
        string saveFilePrefix,
        Encoding encoding)
    {
        var wDots = Math.Max(32, (int)Math.Round(widthMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var maxHeightDots = Math.Max(32, (int)Math.Round(heightMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        using var rendered = RenderCompanionTwoLineBitmap(topLine, bottomLine, wDots, maxHeightDots, dpi, layoutScale, bitmapFontFamily, rotate180);
        using var bmp = CropCompanionBitmapToInk(rendered, dpi, bitmapThreshold);
        var actualHeightMm = bmp.Height / (double)dpi * 25.4;

        var ms = new MemoryStream(capacity: 65536);
        void WriteCmd(string cmd)
        {
            var cmdBytes = encoding.GetBytes(cmd);
            ms.Write(cmdBytes, 0, cmdBytes.Length);
        }

        WriteCmd(FormattableString.Invariant($"SIZE {widthMm:0.###} mm,{actualHeightMm:0.###} mm\r\n"));
        switch (paperSensorMode)
        {
            case AppEnvConfig.PaperSensorMode.BlackMark:
                WriteCmd(FormattableString.Invariant($"BLINE {Math.Max(0, blackMarkMm):0.###} mm,0 mm\r\n"));
                break;
            case AppEnvConfig.PaperSensorMode.Continuous:
                WriteCmd("GAP 0 mm,0 mm\r\n");
                break;
            default:
                WriteCmd(FormattableString.Invariant($"GAP {gapMm:0.###} mm,0 mm\r\n"));
                break;
        }
        if (speed > 0)
            WriteCmd(FormattableString.Invariant($"SPEED {speed}\r\n"));
        if (density > 0)
            WriteCmd(FormattableString.Invariant($"DENSITY {density}\r\n"));
        if (!string.IsNullOrWhiteSpace(codePage))
            WriteCmd($"CODEPAGE {codePage.Trim()}\r\n");
        if (!string.IsNullOrWhiteSpace(charSet))
            WriteCmd($"SET CHARSET {charSet.Trim()}\r\n");
        WriteCmd("DIRECTION 1\r\n");
        var refY = AppEnvConfig.ResolveCompanionReferenceYDots();
        WriteCmd(refY == 0 ? "REFERENCE 0,0\r\n" : FormattableString.Invariant($"REFERENCE 0,{refY}\r\n"));
        WriteRibbonSetup(WriteCmd);
        WriteCutModeSetup(WriteCmd, cutAfterPrint);
        WriteCmd("CLS\r\n");

        var widthBytes = bmp.Width / 8;
        if (debugSaveBitmap)
            SaveBitmapForDebug(bmp, debugBitmapPath);
        if (savePrintImage)
            NameLabelPrintSave.SaveBitmap(saveFileStamp, bmp, saveFilePrefix);

        var bitmapData = ToTscBitmapData(bmp, bitmapThreshold, bitmapBoldPx);
        WriteCmd($"BITMAP 0,0,{widthBytes},{bmp.Height},0,");
        ms.Write(bitmapData, 0, bitmapData.Length);
        WriteCmd("\r\n");
        AppendPrintFeedThenCut(
            WriteCmd,
            cutAfterPrint,
            paperSensorMode,
            blackMarkPostFeedSteps,
            cutFeedBeforeCutSteps,
            labelHeightMm: actualHeightMm,
            companionContinuousFeed: paperSensorMode == AppEnvConfig.PaperSensorMode.Continuous);
        return ms.ToArray();
    }

    /// <summary>TSPL FEED 單次上限 9999 dots，超過時分段送。</summary>
    private static void AppendFeedSteps(Action<string> writeCmd, int totalSteps)
    {
        var remaining = Math.Max(0, totalSteps);
        while (remaining > 0)
        {
            var chunk = Math.Min(remaining, 9999);
            writeCmd(FormattableString.Invariant($"FEED {chunk}\r\n"));
            remaining -= chunk;
        }
    }

    private static void SaveTsplDebugIfEnabled(string prefix, byte[] payload, Encoding encoding)
    {
        if (!AppEnvConfig.SaveTsplDebug)
            return;

        try
        {
            var folder = AppEnvConfig.PrintSaveFolder;
            Directory.CreateDirectory(folder);
            var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", System.Globalization.CultureInfo.InvariantCulture);
            var path = Path.Combine(folder, $"{prefix}-{stamp}.tspl.txt");
            File.WriteAllText(path, encoding.GetString(payload), encoding);
        }
        catch
        {
            // 除錯存檔失敗不可中斷列印。
        }
    }

    /// <summary>依設定送出碳帶模式：OFF=直接感熱（無碳帶紙）、ON=熱轉印；未設定則不送，沿用印表機自身設定。</summary>
    private static void WriteRibbonSetup(Action<string> writeCmd)
    {
        if (AppEnvConfig.TscRibbon is not bool useRibbon)
            return;

        writeCmd(useRibbon ? "SET RIBBON ON\r\n" : "SET RIBBON OFF\r\n");
    }

    /// <summary>關閉印表機自動裁切，改由 PRINT → FEED → CUT 明確控制順序。</summary>
    private static void WriteCutModeSetup(Action<string> writeCmd, bool cutAfterPrint)
    {
        if (cutAfterPrint)
        {
            writeCmd("SET CUTTER OFF\r\n");
            writeCmd("SET BACK OFF\r\n");
            writeCmd("SET PEEL OFF\r\n");
            writeCmd("SET TEAR OFF\r\n");
        }
        else
        {
            writeCmd("SET TEAR ON\r\n");
        }
    }

    /// <summary>固定順序：PRINT → DELAY（等列印完成）→ FEED → CUT。</summary>
    private static void AppendPrintFeedThenCut(
        Action<string> writeCmd,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        double labelHeightMm = 0,
        bool companionContinuousFeed = false)
    {
        writeCmd("\r\nPRINT 1,1\r\n");
        if (!cutAfterPrint)
            return;

        if (companionContinuousFeed)
        {
            var delayMs = AppEnvConfig.ResolveCompanionPrintDelayMs(labelHeightMm, AppEnvConfig.LabelWidthMm);
            writeCmd(FormattableString.Invariant($"DELAY {delayMs}\r\n"));
            var feedBeforeCut = AppEnvConfig.ResolveCompanionPostPrintFeedSteps(labelHeightMm);
            if (feedBeforeCut > 0)
                AppendFeedSteps(writeCmd, feedBeforeCut);
        }
        else
        {
            var feedBeforeCut = ResolveFeedBeforeCutSteps(paperSensorMode, blackMarkPostFeedSteps, cutFeedBeforeCutSteps);
            if (feedBeforeCut > 0)
                AppendFeedSteps(writeCmd, feedBeforeCut);
        }

        writeCmd("CUT\r\n");
    }

    private static int ResolveFeedBeforeCutSteps(
        AppEnvConfig.PaperSensorMode paperSensorMode,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps)
    {
        if (cutFeedBeforeCutSteps > 0)
            return cutFeedBeforeCutSteps;

        return paperSensorMode == AppEnvConfig.PaperSensorMode.BlackMark
            ? blackMarkPostFeedSteps
            : 0;
    }

    private static Bitmap CropCompanionBitmapToInk(Bitmap src, int dpi, int threshold)
    {
        var top = -1;
        var bottom = -1;
        for (var y = 0; y < src.Height; y++)
        {
            for (var x = 0; x < src.Width; x++)
            {
                var pixel = src.GetPixel(x, y);
                var gray = (pixel.R + pixel.G + pixel.B) / 3;
                if (gray >= threshold)
                    continue;

                if (top < 0)
                    top = y;
                bottom = y;
            }
        }

        if (top < 0 || bottom < top)
            return (Bitmap)src.Clone();

        var padX = Math.Max(1, (int)Math.Round(0.4 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var padBottom = Math.Max(1, (int)Math.Round(0.4 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var cropTop = top;
        var cropBottom = Math.Min(src.Height - 1, bottom + padBottom);
        var cropLeft = Math.Max(0, padX);
        var cropRight = Math.Min(src.Width - 1, src.Width - 1 - padX);
        var cropW = Math.Max(32, cropRight - cropLeft + 1);
        var cropH = Math.Max(32, cropBottom - cropTop + 1);

        var alignedWidth = ((cropW + 31) / 32) * 32;
        var cropped = new Bitmap(alignedWidth, cropH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        cropped.SetResolution(src.HorizontalResolution, src.VerticalResolution);
        using (var g = Graphics.FromImage(cropped))
        {
            g.Clear(Color.White);
            g.DrawImage(src, new Rectangle(0, 0, cropW, cropH), new Rectangle(cropLeft, cropTop, cropW, cropH), GraphicsUnit.Pixel);
        }

        return cropped;
    }

    private static Bitmap RenderCompanionVoucherBitmap(
        string title,
        IReadOnlyList<string> bodyLines,
        string serialLine,
        int widthDots,
        int fontBudgetDots,
        int dpi,
        double layoutScale,
        string preferredFontFamily,
        bool rotate180)
    {
        var families = BuildFontFamilies(preferredFontFamily);
        // 以較小基準預算避免字級被 GRID_HEIGHT 再放大，讓版面接近緊湊兌換券樣式。
        var referenceBudgetDots = Math.Max(32, (int)Math.Round(32.0 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var budgetBoost = Math.Clamp(fontBudgetDots / (float)referenceBudgetDots, 0.7f, 1.15f);
        var scale = (float)Math.Clamp(layoutScale * budgetBoost, 0.001, 1.2);
        // 窄紙（約 4cm）左右只留極小邊距，讓文字盡量撐滿紙寬。
        var padX = Math.Max(1, (int)Math.Round(0.3 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var padTop = Math.Max(1, (int)Math.Round(0.6 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var padBottom = Math.Max(1, (int)Math.Round(0.6 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var lineGapDots = Math.Max(1, (int)Math.Round(0.35 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var innerW = Math.Max(16f, widthDots - padX * 2f);
        var bodyLineMaxH = Math.Max(12f, innerW * 0.085f);
        // 兩行標題以較長那行決定字級。titleStroke 是白字外側的黑框厚度。
        var titleMaxH = Math.Max(16f, Math.Min(innerW * 0.16f, bodyLineMaxH * 1.7f));
        var titleStroke = Math.Max(2f, (float)Math.Round(0.28 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var titleInnerW = Math.Max(16f, innerW - titleStroke * 2f);

        var hasTitle = title.Length > 0;
        var hasSerial = serialLine.Length > 0;
        var bodyCount = bodyLines.Count;

        using var measureBmp = new Bitmap(4, 4);
        using var measureG = Graphics.FromImage(measureBmp);
        measureG.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        var fittedLines = new List<(string Text, Font Font, SizeF Size, bool Wrapped, float Stroke)>();
        var fontsToDispose = new List<Font>();

        try
        {
            if (hasTitle)
            {
                var titleLines = title.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var longest = titleLines.OrderByDescending(static line => line.Length).First();
                var (font, size) = FitCompanionLine(measureG, longest, titleInnerW, titleMaxH, 1f, families);
                fontsToDispose.Add(font);
                var lineSize = new SizeF(size.Width, size.Height + titleStroke * 2f);
                foreach (var line in titleLines)
                    fittedLines.Add((line, font, lineSize, false, titleStroke));
            }

            for (var i = 0; i < bodyCount; i++)
            {
                var bodyLine = bodyLines[i];
                // 內文以單行塞滿可用寬度；過長才自動縮小。layoutScale=1 避免再被二次縮小造成左右空白。
                var (font, size) = FitCompanionLine(measureG, bodyLine, innerW, bodyLineMaxH, 1f, families);
                fontsToDispose.Add(font);
                fittedLines.Add((bodyLine, font, size, false, 0f));
            }

            if (hasSerial)
            {
                var footerLines = serialLine.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                for (var i = 0; i < footerLines.Length; i++)
                {
                    var footerLine = footerLines[i];
                    var maxH = i == 0
                        ? Math.Max(14f, Math.Min(innerW * 0.12f, bodyLineMaxH * 1.35f))
                        : bodyLineMaxH;
                    var (font, size) = FitCompanionLine(measureG, footerLine, innerW, maxH, 1f, families);
                    fontsToDispose.Add(font);
                    fittedLines.Add((footerLine, font, size, false, 0f));
                }
            }

            var gapsTotal = Math.Max(0, fittedLines.Count - 1) * lineGapDots;
            var contentH = padTop
                + fittedLines.Sum(line => line.Size.Height)
                + gapsTotal
                + padBottom;
            var heightDots = Math.Max(32, (int)Math.Ceiling(contentH));

            using var realBmp = new Bitmap(widthDots, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            realBmp.SetResolution(dpi, dpi);
            using (var g = Graphics.FromImage(realBmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                using var brush = new SolidBrush(Color.Black);
                using var singleLineFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.None,
                    FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
                };
                using var wrappedFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.None
                };

                var y = (float)padTop;
                for (var i = 0; i < fittedLines.Count; i++)
                {
                    var line = fittedLines[i];
                    var format = line.Wrapped ? wrappedFormat : singleLineFormat;
                    if (line.Stroke > 0f)
                    {
                        var textH = Math.Max(1f, line.Size.Height - line.Stroke * 2f);
                        var rect = new RectangleF(padX, y + line.Stroke, innerW, textH);
                        DrawCompanionOutlineString(g, line.Text, line.Font, rect, line.Stroke);
                    }
                    else
                    {
                        var rect = new RectangleF(padX, y, innerW, line.Size.Height);
                        g.DrawString(line.Text, line.Font, brush, rect, format);
                    }

                    y += line.Size.Height;
                    if (i < fittedLines.Count - 1)
                        y += lineGapDots;
                }
            }

            var alignedWidth = ((widthDots + 31) / 32) * 32;
            var alignedBmp = new Bitmap(alignedWidth, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            alignedBmp.SetResolution(dpi, dpi);
            using (var gAligned = Graphics.FromImage(alignedBmp))
            {
                gAligned.Clear(Color.White);
                gAligned.DrawImageUnscaled(realBmp, 0, 0);
            }

            if (rotate180)
                alignedBmp.RotateFlip(RotateFlipType.Rotate180FlipNone);

            return alignedBmp;
        }
        finally
        {
            foreach (var font in fontsToDispose)
                font.Dispose();
        }
    }

    /// <summary>白字黑框：先沿字形外緣畫黑線，再把字形內部填白。</summary>
    private static void DrawCompanionOutlineString(
        Graphics g,
        string text,
        Font font,
        RectangleF rect,
        float stroke)
    {
        using var path = new GraphicsPath(FillMode.Alternate);
        using var format = (StringFormat)StringFormat.GenericTypographic.Clone();
        format.Alignment = StringAlignment.Near;
        format.LineAlignment = StringAlignment.Near;
        format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.NoClip;

        path.AddString(text, font.FontFamily, (int)font.Style, font.Size, PointF.Empty, format);
        if (path.PointCount == 0)
            return;

        var bounds = path.GetBounds();
        var dx = rect.X + (rect.Width - bounds.Width) / 2f - bounds.X;
        var dy = rect.Y + (rect.Height - bounds.Height) / 2f - bounds.Y;
        using (var matrix = new Matrix())
        {
            matrix.Translate(dx, dy);
            path.Transform(matrix);
        }

        var previousSmoothing = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        // 筆畫以輪廓線為中心，白底會蓋掉內側一半，所以筆寬用兩倍，外側才留得下 stroke。
        using var pen = new Pen(Color.Black, Math.Max(1f, stroke * 2f))
        {
            LineJoin = LineJoin.Round,
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        g.DrawPath(pen, path);
        using var white = new SolidBrush(Color.White);
        g.FillPath(white, path);
        g.SmoothingMode = previousSmoothing;
    }

    private static Bitmap RenderCompanionTwoLineBitmap(
        string topLine,
        string bottomLine,
        int widthDots,
        int maxHeightDots,
        int dpi,
        double layoutScale,
        string preferredFontFamily,
        bool rotate180)
    {
        var families = BuildFontFamilies(preferredFontFamily);
        var scale = (float)Math.Clamp(layoutScale, 0.001, 2.0);
        var padX = Math.Max(2, (int)Math.Round(0.5 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        const int padTop = 0;
        var padBottom = Math.Max(2, (int)Math.Round(0.5 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var lineGapDots = Math.Max(2, (int)Math.Round(0.6 / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var innerW = Math.Max(16f, widthDots - padX * 2f);
        var perLineMaxH = Math.Max(16f, (maxHeightDots - padBottom - lineGapDots) / 2f);

        using var measureBmp = new Bitmap(4, 4);
        using var measureG = Graphics.FromImage(measureBmp);
        measureG.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        var hasTop = topLine.Length > 0;
        var hasBottom = bottomLine.Length > 0;
        SizeF topSize = default;
        SizeF bottomSize = default;
        Font? topFont = null;
        Font? bottomFont = null;

        try
        {
            if (hasTop)
                (topFont, topSize) = FitCompanionLine(measureG, topLine, innerW, perLineMaxH, scale, families);
            if (hasBottom)
                (bottomFont, bottomSize) = FitCompanionLine(measureG, bottomLine, innerW, perLineMaxH, scale, families);

            var contentH = padTop
                + (hasTop ? topSize.Height : 0f)
                + (hasTop && hasBottom ? lineGapDots : 0)
                + (hasBottom ? bottomSize.Height : 0f)
                + padBottom;
            var heightDots = Math.Max(32, (int)Math.Ceiling(contentH));

            using var realBmp = new Bitmap(widthDots, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            realBmp.SetResolution(dpi, dpi);
            using (var g = Graphics.FromImage(realBmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                using var brush = new SolidBrush(Color.Black);
                using var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.None,
                    FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
                };

                var y = (float)padTop;
                if (hasTop && topFont != null)
                {
                    var rect = new RectangleF(padX, y, innerW, topSize.Height);
                    g.DrawString(topLine, topFont, brush, rect, format);
                    y += topSize.Height;
                }

                if (hasTop && hasBottom)
                    y += lineGapDots;

                if (hasBottom && bottomFont != null)
                {
                    var rect = new RectangleF(padX, y, innerW, bottomSize.Height);
                    g.DrawString(bottomLine, bottomFont, brush, rect, format);
                }
            }

            var alignedWidth = ((widthDots + 31) / 32) * 32;
            var alignedBmp = new Bitmap(alignedWidth, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            alignedBmp.SetResolution(dpi, dpi);
            using (var gAligned = Graphics.FromImage(alignedBmp))
            {
                gAligned.Clear(Color.White);
                gAligned.DrawImageUnscaled(realBmp, 0, 0);
            }

            if (rotate180)
                alignedBmp.RotateFlip(RotateFlipType.Rotate180FlipNone);

            return alignedBmp;
        }
        finally
        {
            topFont?.Dispose();
            bottomFont?.Dispose();
        }
    }

    private static (Font Font, SizeF Size) FitCompanionLine(
        Graphics g,
        string line,
        float innerW,
        float maxH,
        float layoutScale,
        string[] families)
    {
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Near,
            Trimming = StringTrimming.None,
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
        };

        var widthLimit = innerW * 0.98f;
        var heightLimit = maxH * 0.98f;
        var low = 7f;
        var high = Math.Max(10f, heightLimit);

        Font? best = null;
        SizeF bestSize = default;
        for (var iter = 0; iter < 40 && high - low > 0.25f; iter++)
        {
            var mid = (low + high) * 0.5f;
            using var candidate = CreateFont(families, mid);
            if (candidate == null)
            {
                high = mid - 0.25f;
                continue;
            }

            var size = MeasureCompanionLine(g, line, candidate, widthLimit, heightLimit, format);
            if (size.Width <= widthLimit && size.Height <= heightLimit)
            {
                best?.Dispose();
                best = new Font(candidate.FontFamily, candidate.Size, candidate.Style, candidate.Unit);
                bestSize = size;
                low = mid;
            }
            else
            {
                high = mid - 0.25f;
            }
        }

        best ??= CreateFont(families, low) ?? new Font("Microsoft JhengHei", low, FontStyle.Bold, GraphicsUnit.Pixel);
        if (bestSize.IsEmpty)
            bestSize = MeasureCompanionLine(g, line, best, widthLimit, heightLimit, format);

        var scaledPt = Math.Max(8f, best.Size * layoutScale);
        var scaled = new Font(best.FontFamily, scaledPt, best.Style, GraphicsUnit.Pixel);
        best.Dispose();

        var scaledSize = MeasureCompanionLine(g, line, scaled, widthLimit, heightLimit, format);
        while ((scaledSize.Width > widthLimit || scaledSize.Height > heightLimit) && scaledPt > 8f)
        {
            scaledPt -= 0.5f;
            scaled.Dispose();
            scaled = new Font(scaled.FontFamily, scaledPt, scaled.Style, GraphicsUnit.Pixel);
            scaledSize = MeasureCompanionLine(g, line, scaled, widthLimit, heightLimit, format);
        }

        return (scaled, scaledSize);
    }

    private static (Font Font, SizeF Size) FitCompanionWrappedBlock(
        Graphics g,
        string text,
        float innerW,
        float layoutScale,
        string[] families,
        float maxPx = 22f)
    {
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Near,
            Trimming = StringTrimming.None
        };

        var widthLimit = innerW * 0.98f;
        var measureHeight = Math.Max(256f, innerW * 4f);
        var low = Math.Max(7f, 8f * layoutScale);
        var high = Math.Max(low + 1f, Math.Min(innerW * 0.16f, maxPx));

        Font? best = null;
        SizeF bestSize = default;
        for (var iter = 0; iter < 40 && high - low > 0.25f; iter++)
        {
            var mid = (low + high) * 0.5f;
            using var candidate = CreateFont(families, mid);
            if (candidate == null)
            {
                high = mid - 0.25f;
                continue;
            }

            var size = MeasureCompanionWrappedBlock(g, text, candidate, widthLimit, measureHeight, format);
            if (size.Width <= widthLimit * 1.02f)
            {
                best?.Dispose();
                best = new Font(candidate.FontFamily, candidate.Size, candidate.Style, candidate.Unit);
                bestSize = size;
                low = mid;
            }
            else
            {
                high = mid - 0.25f;
            }
        }

        best ??= CreateFont(families, low) ?? new Font("Microsoft JhengHei", low, FontStyle.Bold, GraphicsUnit.Pixel);
        if (bestSize.IsEmpty)
            bestSize = MeasureCompanionWrappedBlock(g, text, best, widthLimit, measureHeight, format);

        return (best, bestSize);
    }

    private static SizeF MeasureCompanionWrappedBlock(
        Graphics g,
        string text,
        Font font,
        float widthLimit,
        float measureHeight,
        StringFormat format)
    {
        var size = g.MeasureString(text, font, new SizeF(widthLimit, measureHeight), format);
        if (text.Any(ch => ch > 127))
            size.Width = Math.Min(size.Width, widthLimit) * 1.02f;

        return size;
    }

    private static SizeF MeasureCompanionLine(Graphics g, string line, Font font, float widthLimit, float heightLimit, StringFormat format)
    {
        var size = g.MeasureString(line, font, new SizeF(widthLimit, heightLimit), format);
        if (line.Any(ch => ch > 127))
            size.Width *= 1.06f;

        return size;
    }

    private static void DrawFittedCenteredLine(
        Graphics g,
        string line,
        RectangleF bounds,
        float layoutScale,
        string preferredFontFamily,
        StringAlignment verticalAlign = StringAlignment.Center)
    {
        if (string.IsNullOrWhiteSpace(line))
            return;

        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = verticalAlign,
            Trimming = StringTrimming.None,
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
        };

        var families = BuildFontFamilies(preferredFontFamily);
        var padX = Math.Max(2f, bounds.Width * 0.03f);
        float padTop;
        float padBottom;
        switch (verticalAlign)
        {
            case StringAlignment.Near:
                padTop = 1f;
                padBottom = Math.Max(2f, bounds.Height * 0.02f);
                break;
            case StringAlignment.Far:
                padTop = Math.Max(2f, bounds.Height * 0.02f);
                padBottom = 1f;
                break;
            default:
                padTop = padBottom = Math.Max(2f, bounds.Height * 0.03f);
                break;
        }

        var inner = new RectangleF(
            bounds.X + padX,
            bounds.Y + padTop,
            Math.Max(4f, bounds.Width - padX * 2f),
            Math.Max(4f, bounds.Height - padTop - padBottom));

        var low = Math.Max(10f, 12f * layoutScale);
        var high = Math.Min(inner.Width * 0.75f, inner.Height * 0.92f) * layoutScale;
        high = Math.Max(low, high);

        Font? best = null;
        for (var iter = 0; iter < 36 && high - low > 0.35f; iter++)
        {
            var mid = (low + high) * 0.5f;
            using var candidate = CreateFont(families, mid);
            if (candidate == null)
            {
                high = mid - 0.5f;
                continue;
            }

            var size = g.MeasureString(line, candidate, new SizeF(inner.Width, inner.Height), format);
            if (size.Width <= inner.Width * 0.96f && size.Height <= inner.Height * 0.96f)
            {
                best?.Dispose();
                best = new Font(candidate.FontFamily, candidate.Size, candidate.Style, candidate.Unit);
                low = mid;
            }
            else
            {
                high = mid - 0.5f;
            }
        }

        best ??= CreateFont(families, low) ?? new Font("Microsoft JhengHei", low, FontStyle.Bold, GraphicsUnit.Pixel);
        try
        {
            using var brush = new SolidBrush(Color.Black);
            g.DrawString(line, best, brush, inner, format);
        }
        finally
        {
            best.Dispose();
        }
    }

    private static string[] BuildFontFamilies(string preferredFontFamily)
    {
        var preferred = (preferredFontFamily ?? string.Empty).Trim();
        var fallback = new[] { "Microsoft JhengHei", "微軟正黑體", "MingLiU", "新細明體", "PMingLiU", "細明體" };
        return string.IsNullOrWhiteSpace(preferred)
            ? fallback
            : new[] { preferred }.Concat(fallback).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static Font? CreateFont(string[] families, float sizePx)
    {
        foreach (var family in families)
        {
            try
            {
                return new Font(family, sizePx, FontStyle.Bold, GraphicsUnit.Pixel);
            }
            catch
            {
                // try next family
            }
        }

        return null;
    }

    private static Encoding ResolveTsplEncoding(string codePage, string charSet)
    {
        // 文字模式中文建議用 Big5（950）。未指定時維持 UTF-8。
        if (int.TryParse(codePage?.Trim(), out var cp) && cp > 0)
        {
            try { return Encoding.GetEncoding(cp); } catch { }
        }

        if (!string.IsNullOrWhiteSpace(codePage))
        {
            var cpName = codePage.Trim();
            if (cpName.Equals("BIG5", StringComparison.OrdinalIgnoreCase))
                return Encoding.GetEncoding(950);
            if (cpName.Equals("UTF-8", StringComparison.OrdinalIgnoreCase) || cpName.Equals("UTF8", StringComparison.OrdinalIgnoreCase))
                return Encoding.UTF8;
            try { return Encoding.GetEncoding(cpName); } catch { }
        }

        if (!string.IsNullOrWhiteSpace(charSet))
        {
            var cs = charSet.Trim();
            if (cs.Equals("BIG5", StringComparison.OrdinalIgnoreCase))
                return Encoding.GetEncoding(950);
            if (cs.Equals("UTF-8", StringComparison.OrdinalIgnoreCase) || cs.Equals("UTF8", StringComparison.OrdinalIgnoreCase))
                return Encoding.UTF8;
        }

        return Encoding.UTF8;
    }

    internal static byte[] BuildTsplPayload(
        string text,
        int dpi,
        double widthMm,
        double heightMm,
        double gapMm,
        int columns,
        int rows,
        double columnGapMm,
        double rowGapMm,
        double gridHeightMm,
        double layoutScale,
        int charSpacingPx,
        int firstColumnOffsetXPx,
        IReadOnlyList<int> columnOffsetsXPx,
        AppEnvConfig.NameLabelPrintMode printMode,
        string tsplFontName,
        string bitmapFontFamily,
        bool rotate180,
        int speed,
        int density,
        string codePage,
        string charSet,
        int bitmapThreshold,
        int bitmapBoldPx,
        bool debugSaveBitmap,
        string debugBitmapPath,
        bool cutAfterPrint,
        AppEnvConfig.PaperSensorMode paperSensorMode,
        double blackMarkMm,
        int blackMarkPostFeedSteps,
        int cutFeedBeforeCutSteps,
        bool savePrintImage,
        string? saveFileStamp,
        string saveFilePrefix,
        Encoding encoding)
    {
        var wDots = Math.Max(32, (int)Math.Round(widthMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var hDots = Math.Max(32, (int)Math.Round(heightMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var cols = Math.Max(1, columns);
        var rowCount = Math.Max(1, rows);
        var scale = Math.Clamp(layoutScale, 0.001, 2.0);
        int GetColumnOffsetDots(int col)
        {
            if (columnOffsetsXPx != null && col >= 0 && col < columnOffsetsXPx.Count)
                return columnOffsetsXPx[col];
            if (col == 0)
                return firstColumnOffsetXPx;
            return 0;
        }
        var scaledColumnGapMm = columnGapMm * scale;
        var scaledRowGapMm = rowGapMm * scale;
        var colGapDots = Math.Max(0, (int)Math.Round(scaledColumnGapMm / 25.4 * dpi, MidpointRounding.AwayFromZero));
        var minRowGapDots = rowCount > 1
            ? Math.Max(0, (int)Math.Round(2.0 / 25.4 * dpi, MidpointRounding.AwayFromZero))
            : 0;
        var rowGapDots = Math.Max(
            minRowGapDots,
            Math.Max(0, (int)Math.Round(scaledRowGapMm / 25.4 * dpi, MidpointRounding.AwayFromZero)));
        var marginDots = Math.Max(2, (int)Math.Round(Math.Min(wDots, hDots) * 0.02, MidpointRounding.AwayFromZero));
        var totalUsableH = Math.Max(16, hDots - marginDots * 2);
        var targetGridH = gridHeightMm > 0
            ? Math.Max(16, (int)Math.Round(gridHeightMm / 25.4 * dpi, MidpointRounding.AwayFromZero))
            : totalUsableH;
        var gridH = Math.Min(totalUsableH, targetGridH);
        // 版面從上往下排列，各列依序占滿可用高度。
        var gridTop = marginDots;
        var usableW = Math.Max(16, wDots - marginDots * 2 - colGapDots * (cols - 1));
        var usableH = Math.Max(16, gridH - rowGapDots * (rowCount - 1));
        var cellW = Math.Max(8, usableW / cols);
        var cellH = Math.Max(8, usableH / rowCount);
        var safeText = (text ?? string.Empty).Trim().Replace("\"", "'");
        var previewLines = safeText
            .Replace("\r\n", "\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var companionTwoLine = cols == 1 && rowCount == 1 && previewLines.Length >= 2;
        var bmpGridTop = companionTwoLine ? marginDots : gridTop;
        var bmpGridH = companionTwoLine ? totalUsableH : gridH;
        var hasNonAscii = safeText.Any(ch => ch > 127);
        var fontName = string.IsNullOrWhiteSpace(tsplFontName) ? "TSS24.BF2" : tsplFontName.Trim().Replace("\"", "");
        var textRotation = rotate180 ? 180 : 0;

        var ms = new MemoryStream(capacity: 65536);
        void WriteCmd(string cmd)
        {
            var cmdBytes = encoding.GetBytes(cmd);
            ms.Write(cmdBytes, 0, cmdBytes.Length);
        }

        WriteCmd(FormattableString.Invariant($"SIZE {widthMm:0.###} mm,{heightMm:0.###} mm\r\n"));
        switch (paperSensorMode)
        {
            case AppEnvConfig.PaperSensorMode.BlackMark:
                WriteCmd(FormattableString.Invariant($"BLINE {Math.Max(0, blackMarkMm):0.###} mm,0 mm\r\n"));
                break;
            case AppEnvConfig.PaperSensorMode.Continuous:
                WriteCmd("GAP 0 mm,0 mm\r\n");
                break;
            default:
                WriteCmd(FormattableString.Invariant($"GAP {gapMm:0.###} mm,0 mm\r\n"));
                break;
        }
        if (speed > 0)
            WriteCmd(FormattableString.Invariant($"SPEED {speed}\r\n"));
        if (density > 0)
            WriteCmd(FormattableString.Invariant($"DENSITY {density}\r\n"));
        if (!string.IsNullOrWhiteSpace(codePage))
            WriteCmd($"CODEPAGE {codePage.Trim()}\r\n");
        if (!string.IsNullOrWhiteSpace(charSet))
            WriteCmd($"SET CHARSET {charSet.Trim()}\r\n");
        WriteCmd("DIRECTION 1\r\n");
        WriteCmd("REFERENCE 0,0\r\n");
        WriteRibbonSetup(WriteCmd);
        WriteCutModeSetup(WriteCmd, cutAfterPrint);
        WriteCmd("CLS\r\n");

        var useTextMode = printMode switch
        {
            AppEnvConfig.NameLabelPrintMode.Text => true,
            AppEnvConfig.NameLabelPrintMode.Bitmap => false,
            _ => !hasNonAscii
        };

        if (useTextMode)
        {
            var textLines = safeText
                .Replace("\r\n", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var useTwoLineLayout = textLines.Length >= 2;

            // 純英數符號：直接用 TEXT 命令，最清晰也最快。
            for (var row = 0; row < rowCount; row++)
            {
                for (var col = 0; col < cols; col++)
                {
                    var x = marginDots + col * (cellW + colGapDots) + 2 + GetColumnOffsetDots(col);
                    var y = gridTop + row * (cellH + rowGapDots) + 2;

                    if (!useTwoLineLayout)
                    {
                        WriteCmd($"TEXT {x},{y},\"{fontName}\",{textRotation},1,1,\"{safeText}\"\r\n");
                        continue;
                    }

                    var lineHeight = Math.Max(12, cellH / 3);
                    var lineGap = Math.Max(2, lineHeight / 8);
                    var totalH = lineHeight * 2 + lineGap;
                    var startY = y + Math.Max(0, (cellH - totalH) / 2);
                    WriteCmd($"TEXT {x},{startY},\"{fontName}\",{textRotation},1,1,\"{textLines[0].Replace("\"", "'")}\"\r\n");
                    WriteCmd($"TEXT {x},{startY + lineHeight + lineGap},\"{fontName}\",{textRotation},1,1,\"{textLines[1].Replace("\"", "'")}\"\r\n");
                }
            }
        }
        else
        {
            // 中文或混合文字：改用 BITMAP，避免印表機端中文字型不支援造成空白。
            using var bmp = RenderLabelBitmap(safeText, wDots, hDots, dpi, cols, rowCount, colGapDots, rowGapDots, marginDots, bmpGridTop, bmpGridH, scale, charSpacingPx, bitmapFontFamily, firstColumnOffsetXPx, columnOffsetsXPx, rotate180);
            var widthBytes = bmp.Width / 8;
            if (debugSaveBitmap)
                SaveBitmapForDebug(bmp, debugBitmapPath);
            if (savePrintImage)
                NameLabelPrintSave.SaveBitmap(saveFileStamp, bmp, saveFilePrefix);

            var bitmapData = ToTscBitmapData(bmp, bitmapThreshold, bitmapBoldPx);
            WriteCmd($"BITMAP 0,0,{widthBytes},{bmp.Height},0,");
            ms.Write(bitmapData, 0, bitmapData.Length);
            WriteCmd("\r\n");
        }

        AppendPrintFeedThenCut(WriteCmd, cutAfterPrint, paperSensorMode, blackMarkPostFeedSteps, cutFeedBeforeCutSteps);
        return ms.ToArray();
    }

    private static Bitmap RenderLabelBitmap(
        string text,
        int widthDots,
        int heightDots,
        int dpi,
        int cols,
        int rowCount,
        int colGapDots,
        int rowGapDots,
        int marginDots,
        int gridTopDots,
        int gridHeightDots,
        double layoutScale,
        int charSpacingPx,
        string preferredFontFamily,
        int firstColumnOffsetXPx,
        IReadOnlyList<int> columnOffsetsXPx,
        bool rotate180)
    {
        // 先在真實寬度畫布排版，再貼到 32 對齊畫布，避免破壞版面比例。
        using var realBmp = new Bitmap(widthDots, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        realBmp.SetResolution(dpi, dpi);
        using (var g = Graphics.FromImage(realBmp))
        {
            g.Clear(Color.White);
            // 先以高品質灰階渲染字形，再交給後段 threshold 做 1-bit 二值化。
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            int GetColumnOffsetPx(int col)
            {
                if (columnOffsetsXPx != null && col >= 0 && col < columnOffsetsXPx.Count)
                    return columnOffsetsXPx[col];
                if (col == 0)
                    return firstColumnOffsetXPx;
                return 0;
            }

            var availableWidth = Math.Max(8f, widthDots - marginDots * 2f - colGapDots * (cols - 1));
            var availableHeight = Math.Max(8f, gridHeightDots - rowGapDots * (rowCount - 1));
            var cellWidth = Math.Max(4f, availableWidth / cols);
            var cellHeight = Math.Max(4f, availableHeight / rowCount);
            var scale = (float)Math.Clamp(layoutScale, 0.001, 2.0);
            // 為字形預留內距，避免抗鋸齒後筆畫碰撞邊界被裁切。
            var padX = Math.Max(2f, cellWidth * 0.1f * scale);
            var padY = Math.Max(2f, cellHeight * 0.12f * scale);
            var innerWidth = Math.Max(2f, cellWidth - padX * 2f);
            var innerHeight = Math.Max(2f, cellHeight - padY * 2f);
            var textLines = (text ?? string.Empty)
                .Replace("\r\n", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var useTwoLineLayout = textLines.Length >= 2;
            var lineGapPx = Math.Max(4f, 6f * scale);
            var trackingPx = useTwoLineLayout ? 0f : (float)charSpacingPx;
            var layoutFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None,
                // 不裁切文字，避免因格高不足而整段看起來像空白。
                FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
            };

            var preferred = (preferredFontFamily ?? string.Empty).Trim();
            var fallbackFamilies = new[] { "Microsoft JhengHei", "微軟正黑體", "MingLiU", "新細明體", "PMingLiU", "細明體" };
            var families = string.IsNullOrWhiteSpace(preferred)
                ? fallbackFamilies
                : (new[] { preferred }).Concat(fallbackFamilies).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

            static Font? TryFont(string family, float sizePx)
            {
                try
                {
                    return new Font(family, sizePx, FontStyle.Bold, GraphicsUnit.Pixel);
                }
                catch
                {
                    return null;
                }
            }

            Font? best = null;
            // 保底字級，避免字體被縮到幾乎不可見（看起來像沒印）。
            var low = Math.Max(8f, 10f * scale);
            var widthDrivenHigh = innerWidth * (useTwoLineLayout ? 0.38f : 0.42f) * scale;
            var heightSafetyHigh = useTwoLineLayout
                ? innerHeight * 0.42f
                : innerHeight * 0.9f;
            var high = Math.Max(low, Math.Min(widthDrivenHigh, heightSafetyHigh));

            float MeasureTrackedWidth(string raw, Font font)
            {
                if (string.IsNullOrEmpty(raw))
                    return 0f;

                if (Math.Abs(trackingPx) < 0.01f)
                    return g.MeasureString(raw, font, new SizeF(innerWidth, innerHeight), layoutFormat).Width;

                var width = 0f;
                for (var i = 0; i < raw.Length; i++)
                {
                    var ch = raw[i].ToString();
                    var chSize = g.MeasureString(ch, font, new SizeF(4096, innerHeight), layoutFormat);
                    width += chSize.Width;
                    if (i < raw.Length - 1)
                        width += trackingPx;
                }
                return width;
            }

            void DrawTrackedString(string raw, Font font, Brush brush, RectangleF layout)
            {
                if (string.IsNullOrEmpty(raw))
                    return;

                if (Math.Abs(trackingPx) < 0.01f)
                {
                    g.DrawString(raw, font, brush, layout, layoutFormat);
                    return;
                }

                var textWidth = MeasureTrackedWidth(raw, font);
                var textHeight = font.GetHeight(g);
                var startX = layout.X + (layout.Width - textWidth) / 2f;
                var y = layout.Y + (layout.Height - textHeight) / 2f;

                for (var i = 0; i < raw.Length; i++)
                {
                    var ch = raw[i].ToString();
                    var chSize = g.MeasureString(ch, font, new SizeF(4096, layout.Height), layoutFormat);
                    var charRect = new RectangleF(startX, y, chSize.Width + 1f, textHeight + 1f);
                    g.DrawString(ch, font, brush, charRect, layoutFormat);
                    startX += chSize.Width + trackingPx;
                }
            }

            bool FitsInInnerBox(Font font)
            {
                var lineHeight = font.GetHeight(g);
                if (!useTwoLineLayout)
                {
                    var measuredWidth = MeasureTrackedWidth(text ?? string.Empty, font);
                    return measuredWidth <= innerWidth * 0.95f && lineHeight <= innerHeight * 0.95f;
                }

                var firstLine = textLines[0];
                var secondLine = textLines[1];
                var line1Width = MeasureTrackedWidth(firstLine, font);
                var line2Width = MeasureTrackedWidth(secondLine, font);
                var totalHeight = lineHeight * 2f + lineGapPx;
                var maxLineWidth = Math.Max(line1Width, line2Width);
                return maxLineWidth <= innerWidth * 0.95f && totalHeight <= innerHeight * 0.95f;
            }

            for (var iter = 0; iter < 36 && high - low > 0.35f; iter++)
            {
                var mid = (low + high) * 0.5f;
                Font? picked = null;
                foreach (var family in families)
                {
                    picked = TryFont(family, mid);
                    if (picked != null)
                        break;
                }

                if (picked == null)
                {
                    high = mid - 0.5f;
                    continue;
                }

                var fits = FitsInInnerBox(picked);
                if (fits)
                {
                    best?.Dispose();
                    best = picked;
                    low = mid;
                }
                else
                {
                    picked.Dispose();
                    high = mid - 0.5f;
                }
            }

            // 若字串很長導致沒有任何「fit」結果，退到最小字級以維持單行顯示。
            best ??= TryFont("Microsoft JhengHei", low)
                     ?? new Font(SystemFonts.DefaultFont.FontFamily, low, FontStyle.Bold, GraphicsUnit.Pixel);
            try
            {
                using var brush = new SolidBrush(Color.Black);
                for (var row = 0; row < rowCount; row++)
                {
                    for (var col = 0; col < cols; col++)
                    {
                        var x = marginDots + col * (cellWidth + colGapDots) + GetColumnOffsetPx(col);
                        var y = gridTopDots + row * (cellHeight + rowGapDots);
                        var layout = new RectangleF(x + padX, y + padY, innerWidth, innerHeight);
                        if (!useTwoLineLayout)
                        {
                            DrawTrackedString(text ?? string.Empty, best, brush, layout);
                            continue;
                        }

                        var firstLine = textLines[0];
                        var secondLine = textLines[1];
                        var lineHeight = best.GetHeight(g);
                        var totalHeight = lineHeight * 2f + lineGapPx;
                        var startY = layout.Y + (layout.Height - totalHeight) / 2f;

                        var line1Rect = new RectangleF(layout.X, startY, layout.Width, lineHeight + 1f);
                        var line2Rect = new RectangleF(layout.X, startY + lineHeight + lineGapPx, layout.Width, lineHeight + 1f);
                        DrawTrackedString(firstLine, best, brush, line1Rect);
                        DrawTrackedString(secondLine, best, brush, line2Rect);
                    }
                }
            }
            finally
            {
                layoutFormat.Dispose();
                best.Dispose();
            }
        }

        // 部分機種 DMA 以 32-bit 對齊讀取，寬度補到 32 的倍數可避免行尾錯讀雜線。
        var alignedWidth = ((widthDots + 31) / 32) * 32;
        var alignedBmp = new Bitmap(alignedWidth, heightDots, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        alignedBmp.SetResolution(dpi, dpi);
        using (var gAligned = Graphics.FromImage(alignedBmp))
        {
            gAligned.Clear(Color.White);
            gAligned.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            gAligned.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            gAligned.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            gAligned.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
            gAligned.DrawImageUnscaled(realBmp, 0, 0);
        }

        // 先排版完成再整張旋轉，能減少逐字旋轉帶來的鋸齒雜訊。
        if (rotate180)
            alignedBmp.RotateFlip(RotateFlipType.Rotate180FlipNone);

        return alignedBmp;
    }

    private static byte[] ToTscBitmapData(Bitmap bmp, int threshold, int boldPx)
    {
        var w = bmp.Width;
        var h = bmp.Height;
        var widthBytes = (w + 7) / 8;
        var outBuf = new byte[widthBytes * h];
        var th = Math.Clamp(threshold, 0, 255);
        var radius = Math.Max(0, boldPx);

        bool IsBlackAt(int xx, int yy)
        {
            if (xx < 0 || xx >= w || yy < 0 || yy >= h)
                return false;

            var pixel = bmp.GetPixel(xx, yy);
            var lum = (pixel.R * 299 + pixel.G * 587 + pixel.B * 114) / 1000;
            return lum < th;
        }

        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                var isBlack = IsBlackAt(x, y);
                if (!isBlack && radius > 0)
                {
                    for (var dy = -radius; dy <= radius && !isBlack; dy++)
                    {
                        for (var dx = -radius; dx <= radius; dx++)
                        {
                            if (dx == 0 && dy == 0)
                                continue;
                            if (IsBlackAt(x + dx, y + dy))
                            {
                                isBlack = true;
                                break;
                            }
                        }
                    }
                }

                if (!isBlack)
                    continue;

                var byteIndex = y * widthBytes + (x / 8);
                var bitIndex = 7 - (x % 8); // TSPL: MSB first
                outBuf[byteIndex] |= (byte)(1 << bitIndex);
            }
        }

        // 某些機種的 BITMAP 位元極性相反：0=黑、1=白，需整體反相。
        for (var i = 0; i < outBuf.Length; i++)
            outBuf[i] = (byte)~outBuf[i];

        return outBuf;
    }

    private static void SaveBitmapForDebug(Bitmap bmp, string savePath)
    {
        try
        {
            var path = string.IsNullOrWhiteSpace(savePath) ? @"C:\test_label.png" : savePath.Trim();
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);
            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
        catch
        {
            // 除錯存檔不可阻斷主流程。
        }
    }
}

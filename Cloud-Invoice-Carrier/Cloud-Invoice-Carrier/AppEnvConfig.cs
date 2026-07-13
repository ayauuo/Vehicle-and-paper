using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cloud_Invoice_Carrier;

/// <summary>從程式目錄讀取 .env（KEY=VALUE），用於切換功能與 TSC 參數。</summary>
internal static class AppEnvConfig
{
    public enum NameLabelPrintMode
    {
        Auto,
        Text,
        Bitmap
    }

    public enum AppMode
    {
        Carrier,
        NameLabel
    }

    public enum PaperSensorMode
    {
        Gap,
        BlackMark,
        Continuous
    }

    public static AppMode Mode { get; private set; } = AppMode.Carrier;

    /// <summary>Windows「印表機與掃描器」中顯示的 TSC 印表機名稱。</summary>
    public static string TscWindowsPrinterName { get; private set; } = "TSC TTP-345";

    public static int TscDpi { get; private set; } = 300;

    public static double LabelWidthMm { get; private set; } = 50;

    public static double LabelHeightMm { get; private set; } = 30;

    public static double LabelGapMm { get; private set; } = 2;

    /// <summary>姓名貼排版欄數（橫向）。</summary>
    public static int NameLabelColumns { get; private set; } = 3;

    /// <summary>姓名貼排版列數（縱向）。</summary>
    public static int NameLabelRows { get; private set; } = 6;

    /// <summary>姓名貼格與格間距（毫米）。</summary>
    public static double NameLabelCellGapMm { get; private set; } = 5;

    /// <summary>姓名貼欄與欄間距（毫米）。</summary>
    public static double NameLabelColumnGapMm { get; private set; } = 5;

    /// <summary>姓名貼列與列間距（毫米）。</summary>
    public static double NameLabelRowGapMm { get; private set; } = 5;

    /// <summary>姓名貼排版可用高度（毫米）。0 表示使用整張標籤高度。</summary>
    public static double NameLabelGridHeightMm { get; private set; } = 0;

    /// <summary>姓名貼排版比例（字與間距一起縮放）。1.0 為原始比例。</summary>
    public static double NameLabelLayoutScale { get; private set; } = 1.0;

    /// <summary>姓名貼字元間距（像素）。正值加大、負值縮小。</summary>
    public static int NameLabelCharSpacingPx { get; private set; } = 0;

    /// <summary>第一欄文字水平位移（像素）。正值往右、負值往左。</summary>
    public static int NameLabelFirstColumnOffsetXPx { get; private set; } = 0;

    /// <summary>各欄文字水平位移（像素）。例如 30,-5,10 對應第 1/2/3 欄。</summary>
    public static int[] NameLabelColumnOffsetsXPx { get; private set; } = Array.Empty<int>();

    /// <summary>姓名貼輸出模式：auto / text / bitmap。</summary>
    public static NameLabelPrintMode NameLabelMode { get; private set; } = NameLabelPrintMode.Auto;

    /// <summary>TSPL TEXT 使用的印表機字型名稱。</summary>
    public static string NameLabelTsplFont { get; private set; } = "TSS24.BF2";

    /// <summary>姓名貼 BITMAP 渲染優先字型（Windows 字型家族名稱）。</summary>
    public static string NameLabelBitmapFontFamily { get; private set; } = "Microsoft JhengHei";

    /// <summary>姓名貼文字是否旋轉 180 度。</summary>
    public static bool NameLabelRotate180 { get; private set; } = false;

    /// <summary>TSPL 列印速度（ips）。0 表示不下指令，沿用機器預設。</summary>
    public static int TscSpeed { get; private set; } = 0;

    /// <summary>TSPL 濃度（1-15）。0 表示不下指令，沿用機器預設。</summary>
    public static int TscDensity { get; private set; } = 0;

    /// <summary>TSPL CODEPAGE（例如 UTF-8）。空字串表示不下指令。</summary>
    public static string TscCodePage { get; private set; } = string.Empty;

    /// <summary>TSPL CHARSET（例如 UTF-8）。空字串表示不下指令。</summary>
    public static string TscCharSet { get; private set; } = string.Empty;

    /// <summary>BITMAP 二值化門檻（0-255，越低越不容易把灰階印成黑點）。</summary>
    public static int BitmapThreshold { get; private set; } = 128;

    /// <summary>BITMAP 字形加粗像素半徑（0 表示不加粗）。</summary>
    public static int BitmapBoldPx { get; private set; } = 0;

    /// <summary>是否將送印前的 BITMAP 存檔（除錯用）。</summary>
    public static bool DebugSaveBitmap { get; private set; } = false;

    /// <summary>送印前 BITMAP 存檔路徑（除錯用）。</summary>
    public static string DebugBitmapPath { get; private set; } = @"C:\test_label.png";

    /// <summary>姓名貼模式：列印完成後是否送出裁刀指令。</summary>
    public static bool TscCutAfterPrint { get; private set; } = false;

    /// <summary>紙張感應模式：gap / blackmark / continuous。</summary>
    public static PaperSensorMode TscPaperSensorMode { get; private set; } = PaperSensorMode.Gap;

    /// <summary>是否使用碳帶。null=不送指令（沿用印表機設定）；false=直接感熱(SET RIBBON OFF)；true=熱轉印(SET RIBBON ON)。</summary>
    public static bool? TscRibbon { get; private set; } = null;

    /// <summary>黑標高度（毫米），僅 blackmark 模式使用。</summary>
    public static double TscBlackMarkMm { get; private set; } = 2;

    /// <summary>黑標感應後裁切前額外走紙步數（dots）。</summary>
    public static int TscBlackMarkPostFeedSteps { get; private set; } = 0;

    /// <summary>TSPL PRINT 與後續 FEED/CUT 之間的 DELAY（毫秒）；0 表示依標籤高度自動估算。</summary>
    public static int TscPostPrintWaitMs { get; private set; } = 0;

    /// <summary>是否將送出的 TSPL 指令存檔（除錯用）。</summary>
    public static bool SaveTsplDebug { get; private set; } = false;

    /// <summary>是否允許在 UI 分別選擇正反面樣式。</summary>
    public static bool CarrierAllowBackTemplateSelection { get; private set; } = true;

    /// <summary>是否顯示「列印內容／列印方式／雙面翻面補償」選項列（隱藏時使用 carrier-layout.json 預設）。</summary>
    public static bool CarrierShowDuplexFlipCompensation { get; private set; } = true;

    /// <summary>是否啟用抽卡輪播模式（輸入載具後以 Cover Flow 抽選卡面，取代手動選版型）。</summary>
    public static bool CarrierDrawModeEnabled { get; private set; } = false;

    /// <summary>是否啟用待機頁廣告輪播（關閉時只顯示第一張靜態廣告圖，不自動切換）。</summary>
    public static bool IdleCarouselEnabled { get; private set; } = true;

    /// <summary>載具條碼是否也印在背面。</summary>
    public static bool CarrierPrintBarcodeOnBack { get; private set; } = true;

    /// <summary>是否列印載具條碼（關閉時前後都不印）。</summary>
    public static bool CarrierPrintBarcodeEnabled { get; private set; } = true;

    /// <summary>列印時是否將合成圖存到本機（預設 C:\test）。</summary>
    public static bool SavePrintImage { get; private set; } = true;

    /// <summary>列印圖片存檔目錄。</summary>
    public static string PrintSaveFolder { get; private set; } = @"C:\test";

    /// <summary>是否啟用 RS232 紙鈔機（關閉時待機頁可點擊進入）。</summary>
    public static bool BillAcceptorEnabled { get; private set; } = true;

    /// <summary>紙鈔機串口名稱（預設 COM3）。</summary>
    public static string BillAcceptorPort { get; private set; } = "COM3";

    /// <summary>資料庫報表專案名稱。</summary>
    public static string CarrierProjectName { get; private set; } = "載具列印";

    /// <summary>是否啟用 Kiosk 全螢幕鎖定（false 時可正常關閉視窗）。</summary>
    public static bool KioskEnabled { get; private set; } = true;

    /// <summary>載具列印時是否一併列印姓名貼（固定前綴 + 遞增序號）。</summary>
    public static bool CarrierAutoNameLabelEnabled { get; private set; } = true;

    /// <summary>連帶姓名貼的固定文字前綴（後接 000、001…）。</summary>
    public static string CarrierNameLabelPrefix { get; private set; } = string.Empty;

    /// <summary>連帶姓名貼序號位數（預設 4 → 0000）。</summary>
    public static int CarrierNameLabelSerialDigits { get; private set; } = 4;

    private static double? _companionLabelWidthMm;
    private static double? _companionLabelHeightMm;
    private static int? _companionColumns;
    private static int? _companionRows;
    private static double? _companionColumnGapMm;
    private static double? _companionRowGapMm;
    private static double? _companionGridHeightMm;
    private static double? _companionLayoutScale;
    private static int? _companionCharSpacingPx;
    private static int? _companionFirstColumnOffsetXPx;
    private static int[]? _companionColumnOffsetsXPx;
    private static NameLabelPrintMode? _companionPrintMode;
    private static string? _companionTsplFont;
    private static string? _companionBitmapFontFamily;
    private static bool? _companionRotate180;
    private static PaperSensorMode? _companionPaperSensorMode;
    private static int? _companionBlackMarkPostFeedSteps;
    private static double? _companionCutFeedMm;
    private static int? _companionCutFeedSteps;
    private static double? _companionCutterOffsetMm;
    private static int? _companionPrintDelayMs;
    private static int? _companionReferenceYDots;

    public static NameLabelLayoutOptions BuildStandardNameLabelLayout() => new()
    {
        LabelWidthMm = LabelWidthMm,
        LabelHeightMm = LabelHeightMm,
        Columns = NameLabelColumns,
        Rows = NameLabelRows,
        ColumnGapMm = NameLabelColumnGapMm,
        RowGapMm = NameLabelRowGapMm,
        GridHeightMm = NameLabelGridHeightMm,
        LayoutScale = NameLabelLayoutScale,
        CharSpacingPx = NameLabelCharSpacingPx,
        FirstColumnOffsetXPx = NameLabelFirstColumnOffsetXPx,
        ColumnOffsetsXPx = NameLabelColumnOffsetsXPx,
        PrintMode = NameLabelMode,
        TsplFont = NameLabelTsplFont,
        BitmapFontFamily = NameLabelBitmapFontFamily,
        Rotate180 = NameLabelRotate180,
        PaperSensorMode = TscPaperSensorMode,
        BlackMarkPostFeedSteps = TscBlackMarkPostFeedSteps,
        CutFeedBeforeCutSteps = 0
    };

    /// <summary>載具連帶姓名貼排版；未設定的 CARRIER_NAME_LABEL_* 欄位回退至 NAME_LABEL_*，欄列預設 1×1。</summary>
    public static NameLabelLayoutOptions BuildCompanionNameLabelLayout() => new()
    {
        LabelWidthMm = _companionLabelWidthMm ?? LabelWidthMm,
        LabelHeightMm = ResolveCompanionLabelHeightMm(),
        Columns = _companionColumns ?? 1,
        Rows = _companionRows ?? 1,
        ColumnGapMm = _companionColumnGapMm ?? NameLabelColumnGapMm,
        RowGapMm = _companionRowGapMm ?? NameLabelRowGapMm,
        GridHeightMm = _companionGridHeightMm ?? NameLabelGridHeightMm,
        LayoutScale = _companionLayoutScale ?? NameLabelLayoutScale,
        CharSpacingPx = _companionCharSpacingPx ?? 0,
        FirstColumnOffsetXPx = _companionFirstColumnOffsetXPx ?? NameLabelFirstColumnOffsetXPx,
        ColumnOffsetsXPx = _companionColumnOffsetsXPx ?? NameLabelColumnOffsetsXPx,
        PrintMode = _companionPrintMode ?? NameLabelMode,
        TsplFont = _companionTsplFont ?? NameLabelTsplFont,
        BitmapFontFamily = _companionBitmapFontFamily ?? NameLabelBitmapFontFamily,
        Rotate180 = _companionRotate180 ?? false,
        PaperSensorMode = _companionPaperSensorMode ?? PaperSensorMode.Continuous,
        BlackMarkPostFeedSteps = _companionBlackMarkPostFeedSteps ?? 0,
        CutFeedBeforeCutSteps = ResolveCompanionCutFeedBeforeCutSteps()
    };

    private static int ResolveCompanionCutFeedBeforeCutSteps()
    {
        if (_companionCutFeedSteps is int steps)
            return Math.Clamp(steps, 0, 20000);

        var mm = _companionCutFeedMm ?? 10;
        return MmToDots(mm, TscDpi);
    }

    /// <summary>
    /// 連續紙裁切：列印後走紙 = 裁刀偏移 + 額外留白（PRINT 已走紙一個 SIZE，勿再加標籤高度）。
    /// </summary>
    internal static int ResolveCompanionPostPrintFeedSteps(double labelHeightMm)
    {
        if (_companionCutFeedSteps is int steps)
            return Math.Clamp(steps, 0, 20000);

        _ = labelHeightMm;
        var offsetMm = _companionCutterOffsetMm ?? 15;
        var extraMm = _companionCutFeedMm ?? 5;
        return MmToDots(offsetMm + extraMm, TscDpi);
    }

    /// <summary>PRINT 完成後才執行 FEED/CUT；0 表示依標籤尺寸與速度自動估算（BITMAP 另加緩衝）。</summary>
    internal static int ResolveCompanionPrintDelayMs(double labelHeightMm, double labelWidthMm = 110)
    {
        if (_companionPrintDelayMs is int ms && ms > 0)
            return Math.Clamp(ms, 200, 60000);
        if (TscPostPrintWaitMs > 0)
            return Math.Clamp(TscPostPrintWaitMs, 200, 60000);

        var ips = TscSpeed > 0 ? TscSpeed : 2;
        var heightMs = (int)Math.Ceiling(Math.Max(1, labelHeightMm) / 25.4 / ips * 1000);
        var widthMs = (int)Math.Ceiling(Math.Max(1, labelWidthMm) / 25.4 / ips * 600);
        return Math.Clamp(heightMs + widthMs + 1200, 2500, 20000);
    }

    internal static int ResolveCompanionReferenceYDots() => _companionReferenceYDots ?? 0;

    /// <summary>連帶姓名貼 SIZE 高度：未設或 0 時用 GRID_HEIGHT_MM，避免誤用 LABEL_HEIGHT_MM（如 135mm）。</summary>
    internal static double ResolveCompanionLabelHeightMm()
    {
        if (_companionLabelHeightMm is double h && h > 0)
            return h;
        if (_companionGridHeightMm is double gh && gh > 0)
            return gh;
        return LabelHeightMm;
    }

    internal static int MmToDots(double mm, int dpi) =>
        mm <= 0 ? 0 : Math.Max(0, (int)Math.Round(mm / 25.4 * dpi, MidpointRounding.AwayFromZero));

    /// <summary>從 carrier-layout.json 套用 UI 預設（.env 存在時仍可覆寫）。</summary>
    public static void ApplyCarrierLayoutDefaults(string? layoutPath)
    {
        if (string.IsNullOrWhiteSpace(layoutPath) || !File.Exists(layoutPath))
            return;

        try
        {
            var json = File.ReadAllText(layoutPath);
            var ui = JsonSerializer.Deserialize<CarrierLayoutUiDefaults>(json, LayoutJsonOptions);
            if (ui == null)
                return;

            if (ui.AllowBackTemplateSelection is bool allowBack)
                CarrierAllowBackTemplateSelection = allowBack;
            if (ui.PrintBarcodeOnBack is bool printBack)
                CarrierPrintBarcodeOnBack = printBack;
            if (ui.ShowDuplexFlipCompensation is bool showDuplex)
                CarrierShowDuplexFlipCompensation = showDuplex;
            if (ui.CarrierDrawModeEnabled is bool drawMode)
                CarrierDrawModeEnabled = drawMode;
            if (ui.SavePrintImage is bool savePrint)
                SavePrintImage = savePrint;
            if (!string.IsNullOrWhiteSpace(ui.BillAcceptorPort))
                BillAcceptorPort = ui.BillAcceptorPort.Trim();
            if (ui.BillAcceptorEnabled is bool billEnabled)
                BillAcceptorEnabled = billEnabled;
            if (!string.IsNullOrWhiteSpace(ui.AppMode))
            {
                var mode = ui.AppMode.Trim();
                Mode = mode.Equals("name_label", StringComparison.OrdinalIgnoreCase)
                    || mode.Equals("namelabel", StringComparison.OrdinalIgnoreCase)
                    || mode.Equals("tsc", StringComparison.OrdinalIgnoreCase)
                    ? AppMode.NameLabel
                    : AppMode.Carrier;
            }
        }
        catch { }
    }

    public static void Load(string startupDirectory)
    {
        var path = Path.Combine(startupDirectory, ".env");
        if (!File.Exists(path))
            return;

        foreach (var rawLine in File.ReadAllLines(path, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;

            var eq = line.IndexOf('=');
            if (eq <= 0)
                continue;

            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim().Trim('"', '\'');
            if (value.Length == 0)
                continue;

            Apply(key, value);
        }
    }

    private static void Apply(string key, string value)
    {
        switch (key.ToUpperInvariant())
        {
            case "APP_MODE":
                Mode = value.Equals("name_label", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("namelabel", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("tsc", StringComparison.OrdinalIgnoreCase)
                    ? AppMode.NameLabel
                    : AppMode.Carrier;
                break;
            case "TSC_WINDOWS_PRINTER_NAME":
            case "TSC_PRINTER_NAME":
                TscWindowsPrinterName = value;
                break;
            case "TSC_DPI":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dpi) && dpi > 0)
                    TscDpi = dpi;
                break;
            case "LABEL_WIDTH_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var w) && w > 0)
                    LabelWidthMm = w;
                break;
            case "LABEL_HEIGHT_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var h) && h > 0)
                    LabelHeightMm = h;
                break;
            case "LABEL_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var g) && g >= 0)
                    LabelGapMm = g;
                break;
            case "NAME_LABEL_COLUMNS":
            case "TSC_NAME_COLUMNS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var cols) && cols > 0)
                    NameLabelColumns = cols;
                break;
            case "NAME_LABEL_ROWS":
            case "TSC_NAME_ROWS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var rows) && rows > 0)
                    NameLabelRows = rows;
                break;
            case "NAME_LABEL_CELL_GAP_MM":
            case "TSC_NAME_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var cellGap) && cellGap >= 0)
                {
                    NameLabelCellGapMm = cellGap;
                    // 舊參數仍可一次同步控制欄距與列距。
                    NameLabelColumnGapMm = cellGap;
                    NameLabelRowGapMm = cellGap;
                }
                break;
            case "NAME_LABEL_COLUMN_GAP_MM":
            case "TSC_NAME_COLUMN_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var colGap) && colGap >= 0)
                    NameLabelColumnGapMm = colGap;
                break;
            case "NAME_LABEL_ROW_GAP_MM":
            case "TSC_NAME_ROW_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var rowGap) && rowGap >= 0)
                    NameLabelRowGapMm = rowGap;
                break;
            case "NAME_LABEL_GRID_HEIGHT_MM":
            case "TSC_NAME_GRID_HEIGHT_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var gridHeightMm) && gridHeightMm >= 0)
                    NameLabelGridHeightMm = gridHeightMm;
                break;
            case "NAME_LABEL_LAYOUT_SCALE":
            case "TSC_NAME_LAYOUT_SCALE":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var layoutScale) && layoutScale > 0)
                    NameLabelLayoutScale = Math.Clamp(layoutScale, 0.001, 2.0);
                break;
            case "NAME_LABEL_CHAR_SPACING_PX":
            case "TSC_NAME_CHAR_SPACING_PX":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var charSpacingPx))
                    NameLabelCharSpacingPx = Math.Clamp(charSpacingPx, -200, 200);
                break;
            case "NAME_LABEL_FIRST_COLUMN_OFFSET_X_PX":
            case "TSC_NAME_FIRST_COLUMN_OFFSET_X_PX":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var firstColumnOffsetPx))
                    NameLabelFirstColumnOffsetXPx = Math.Clamp(firstColumnOffsetPx, -200, 200);
                break;
            case "NAME_LABEL_COLUMN_OFFSETS_X_PX":
            case "TSC_NAME_COLUMN_OFFSETS_X_PX":
                var parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var list = new List<int>(parts.Length);
                foreach (var part in parts)
                {
                    if (int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var offsetPx))
                        list.Add(Math.Clamp(offsetPx, -200, 200));
                }
                NameLabelColumnOffsetsXPx = list.ToArray();
                break;
            case "NAME_LABEL_PRINT_MODE":
            case "TSC_NAME_LABEL_PRINT_MODE":
                if (value.Equals("text", StringComparison.OrdinalIgnoreCase))
                    NameLabelMode = NameLabelPrintMode.Text;
                else if (value.Equals("bitmap", StringComparison.OrdinalIgnoreCase))
                    NameLabelMode = NameLabelPrintMode.Bitmap;
                else
                    NameLabelMode = NameLabelPrintMode.Auto;
                break;
            case "NAME_LABEL_TSPL_FONT":
            case "TSC_NAME_LABEL_TSPL_FONT":
                NameLabelTsplFont = value;
                break;
            case "NAME_LABEL_BITMAP_FONT_FAMILY":
            case "TSC_NAME_LABEL_BITMAP_FONT_FAMILY":
                NameLabelBitmapFontFamily = value;
                break;
            case "NAME_LABEL_ROTATE_180":
            case "TSC_NAME_LABEL_ROTATE_180":
                NameLabelRotate180 =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "TSC_SPEED":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var speed) && speed >= 0)
                    TscSpeed = speed;
                break;
            case "TSC_DENSITY":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var density) && density >= 0)
                    TscDensity = density;
                break;
            case "TSC_CODEPAGE":
                TscCodePage = value;
                break;
            case "TSC_CHARSET":
                TscCharSet = value;
                break;
            case "BITMAP_THRESHOLD":
            case "NAME_LABEL_BITMAP_THRESHOLD":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var threshold))
                    BitmapThreshold = Math.Clamp(threshold, 0, 255);
                break;
            case "BITMAP_BOLD_PX":
            case "NAME_LABEL_BITMAP_BOLD_PX":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var boldPx) && boldPx >= 0)
                    BitmapBoldPx = Math.Min(boldPx, 4);
                break;
            case "DEBUG_SAVE_BITMAP":
            case "NAME_LABEL_DEBUG_SAVE_BITMAP":
                DebugSaveBitmap =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "DEBUG_BITMAP_PATH":
            case "NAME_LABEL_DEBUG_BITMAP_PATH":
                DebugBitmapPath = value;
                break;
            case "TSC_CUT_AFTER_PRINT":
            case "LABEL_CUT_AFTER_PRINT":
            case "TSC_AUTO_CUT":
                TscCutAfterPrint =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "TSC_RIBBON":
            case "TSC_RIBBON_ENABLED":
            case "TSC_USE_RIBBON":
                if (value.Equals("off", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("0", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("false", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("no", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("none", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("direct", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("thermal", StringComparison.OrdinalIgnoreCase))
                {
                    TscRibbon = false;
                }
                else if (value.Equals("on", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("transfer", StringComparison.OrdinalIgnoreCase))
                {
                    TscRibbon = true;
                }
                break;
            case "TSC_PAPER_SENSOR_MODE":
            case "TSC_MEDIA_TYPE":
            case "LABEL_SENSOR_MODE":
                if (value.Equals("blackmark", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("black_mark", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("black-mark", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("mark", StringComparison.OrdinalIgnoreCase))
                {
                    TscPaperSensorMode = PaperSensorMode.BlackMark;
                }
                else if (value.Equals("continuous", StringComparison.OrdinalIgnoreCase)
                         || value.Equals("cont", StringComparison.OrdinalIgnoreCase))
                {
                    TscPaperSensorMode = PaperSensorMode.Continuous;
                }
                else
                {
                    TscPaperSensorMode = PaperSensorMode.Gap;
                }
                break;
            case "TSC_BLACK_MARK_MM":
            case "LABEL_BLACK_MARK_MM":
            case "TSC_BLINE_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var blineMm) && blineMm >= 0)
                    TscBlackMarkMm = blineMm;
                break;
            case "TSC_BLACK_MARK_POST_FEED_STEPS":
            case "LABEL_BLACK_MARK_POST_FEED_STEPS":
            case "TSC_BLACKMARK_POST_FEED_STEPS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var postFeedSteps))
                    TscBlackMarkPostFeedSteps = Math.Clamp(postFeedSteps, 0, 20000);
                break;
            case "CARRIER_ALLOW_BACK_TEMPLATE_SELECTION":
            case "CARRIER_DUAL_TEMPLATE_SELECTABLE":
                CarrierAllowBackTemplateSelection =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "CARRIER_SHOW_DUPLEX_FLIP_COMPENSATION":
            case "CARRIER_SHOW_LANDSCAPE_ANNOT":
                CarrierShowDuplexFlipCompensation =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "CARRIER_DRAW_MODE_ENABLED":
            case "CARRIER_DRAW_MODE":
                CarrierDrawModeEnabled =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "IDLE_CAROUSEL_ENABLED":
            case "AD_CAROUSEL_ENABLED":
            case "CARRIER_AD_CAROUSEL_ENABLED":
                IdleCarouselEnabled = ParseBool(value);
                break;
            case "CARRIER_PRINT_BARCODE_ON_BACK":
            case "CARRIER_INCLUDE_BARCODE_ON_BACK":
                CarrierPrintBarcodeOnBack =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "CARRIER_PRINT_BARCODE":
            case "CARRIER_PRINT_BARCODE_ENABLED":
                CarrierPrintBarcodeEnabled =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "SAVE_PRINT_IMAGE":
            case "CARRIER_SAVE_PRINT_IMAGE":
            case "PRINT_SAVE_IMAGE":
                SavePrintImage =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "PRINT_SAVE_FOLDER":
            case "SAVE_PRINT_IMAGE_FOLDER":
            case "CARRIER_PRINT_SAVE_FOLDER":
                PrintSaveFolder = value;
                break;
            case "SAVE_TSPL_DEBUG":
            case "TSC_SAVE_TSPL_DEBUG":
                SaveTsplDebug =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "TSC_POST_PRINT_WAIT_MS":
            case "CARRIER_NAME_LABEL_POST_PRINT_WAIT_MS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var postPrintWaitMs))
                    TscPostPrintWaitMs = Math.Clamp(postPrintWaitMs, 0, 10000);
                break;
            case "BILL_ACCEPTOR_ENABLED":
            case "CARRIER_BILL_ACCEPTOR_ENABLED":
                BillAcceptorEnabled =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "BILL_ACCEPTOR_PORT":
            case "CARRIER_BILL_ACCEPTOR_PORT":
                if (!string.IsNullOrWhiteSpace(value))
                    BillAcceptorPort = value.Trim();
                break;
            case "CARRIER_PROJECT_NAME":
            case "PROJECT_NAME":
                CarrierProjectName = value;
                break;
            case "KIOSK_ENABLED":
            case "KIOSK_MODE":
                KioskEnabled =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "CARRIER_AUTO_NAME_LABEL_ENABLED":
            case "CARRIER_WITH_NAME_LABEL":
                CarrierAutoNameLabelEnabled =
                    value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase);
                break;
            case "CARRIER_NAME_LABEL_PREFIX":
                CarrierNameLabelPrefix = value;
                break;
            case "CARRIER_NAME_LABEL_SERIAL_DIGITS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var serialDigits))
                    CarrierNameLabelSerialDigits = Math.Clamp(serialDigits, 1, 10);
                break;
            case "CARRIER_NAME_LABEL_WIDTH_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionW) && companionW > 0)
                    _companionLabelWidthMm = companionW;
                break;
            case "CARRIER_NAME_LABEL_HEIGHT_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionH) && companionH > 0)
                    _companionLabelHeightMm = companionH;
                break;
            case "CARRIER_NAME_LABEL_COLUMNS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionCols) && companionCols > 0)
                    _companionColumns = companionCols;
                break;
            case "CARRIER_NAME_LABEL_ROWS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionRows) && companionRows > 0)
                    _companionRows = companionRows;
                break;
            case "CARRIER_NAME_LABEL_COLUMN_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionColGap) && companionColGap >= 0)
                    _companionColumnGapMm = companionColGap;
                break;
            case "CARRIER_NAME_LABEL_ROW_GAP_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionRowGap) && companionRowGap >= 0)
                    _companionRowGapMm = companionRowGap;
                break;
            case "CARRIER_NAME_LABEL_GRID_HEIGHT_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionGridH) && companionGridH >= 0)
                    _companionGridHeightMm = companionGridH;
                break;
            case "CARRIER_NAME_LABEL_LAYOUT_SCALE":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionScale) && companionScale > 0)
                    _companionLayoutScale = Math.Clamp(companionScale, 0.001, 2.0);
                break;
            case "CARRIER_NAME_LABEL_CHAR_SPACING_PX":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionCharSpacing))
                    _companionCharSpacingPx = Math.Clamp(companionCharSpacing, -200, 200);
                break;
            case "CARRIER_NAME_LABEL_FIRST_COLUMN_OFFSET_X_PX":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionFirstColOffset))
                    _companionFirstColumnOffsetXPx = Math.Clamp(companionFirstColOffset, -200, 200);
                break;
            case "CARRIER_NAME_LABEL_COLUMN_OFFSETS_X_PX":
                _companionColumnOffsetsXPx = ParseColumnOffsets(value);
                break;
            case "CARRIER_NAME_LABEL_PRINT_MODE":
                _companionPrintMode = ParseNameLabelPrintMode(value);
                break;
            case "CARRIER_NAME_LABEL_TSPL_FONT":
                _companionTsplFont = value;
                break;
            case "CARRIER_NAME_LABEL_BITMAP_FONT_FAMILY":
                _companionBitmapFontFamily = value;
                break;
            case "CARRIER_NAME_LABEL_ROTATE_180":
                _companionRotate180 = ParseBool(value);
                break;
            case "CARRIER_NAME_LABEL_PAPER_SENSOR_MODE":
            case "CARRIER_NAME_LABEL_MEDIA_TYPE":
                _companionPaperSensorMode = ParsePaperSensorMode(value);
                break;
            case "CARRIER_NAME_LABEL_BLACK_MARK_POST_FEED_STEPS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionFeedSteps))
                    _companionBlackMarkPostFeedSteps = Math.Clamp(companionFeedSteps, 0, 20000);
                break;
            case "CARRIER_NAME_LABEL_CUT_FEED_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var companionCutFeedMm) && companionCutFeedMm >= 0)
                    _companionCutFeedMm = companionCutFeedMm;
                break;
            case "CARRIER_NAME_LABEL_CUT_FEED_STEPS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionCutFeedSteps))
                    _companionCutFeedSteps = Math.Clamp(companionCutFeedSteps, 0, 20000);
                break;
            case "CARRIER_NAME_LABEL_CUTTER_OFFSET_MM":
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var cutterOffsetMm) && cutterOffsetMm >= 0)
                    _companionCutterOffsetMm = cutterOffsetMm;
                break;
            case "CARRIER_NAME_LABEL_PRINT_DELAY_MS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionPrintDelayMs))
                    _companionPrintDelayMs = Math.Clamp(companionPrintDelayMs, 0, 60000);
                break;
            case "CARRIER_NAME_LABEL_REFERENCE_Y_DOTS":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var companionRefY))
                    _companionReferenceYDots = Math.Clamp(companionRefY, -200, 200);
                break;
        }
    }

    private static int[] ParseColumnOffsets(string value)
    {
        var parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var list = new List<int>(parts.Length);
        foreach (var part in parts)
        {
            if (int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var offsetPx))
                list.Add(Math.Clamp(offsetPx, -200, 200));
        }

        return list.ToArray();
    }

    private static NameLabelPrintMode ParseNameLabelPrintMode(string value)
    {
        if (value.Equals("text", StringComparison.OrdinalIgnoreCase))
            return NameLabelPrintMode.Text;
        if (value.Equals("bitmap", StringComparison.OrdinalIgnoreCase))
            return NameLabelPrintMode.Bitmap;
        return NameLabelPrintMode.Auto;
    }

    private static bool ParseBool(string value) =>
        value.Equals("1", StringComparison.OrdinalIgnoreCase)
        || value.Equals("true", StringComparison.OrdinalIgnoreCase)
        || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
        || value.Equals("on", StringComparison.OrdinalIgnoreCase);

    private static PaperSensorMode ParsePaperSensorMode(string value)
    {
        if (value.Equals("blackmark", StringComparison.OrdinalIgnoreCase)
            || value.Equals("black_mark", StringComparison.OrdinalIgnoreCase)
            || value.Equals("black-mark", StringComparison.OrdinalIgnoreCase)
            || value.Equals("mark", StringComparison.OrdinalIgnoreCase))
        {
            return PaperSensorMode.BlackMark;
        }

        if (value.Equals("continuous", StringComparison.OrdinalIgnoreCase)
            || value.Equals("cont", StringComparison.OrdinalIgnoreCase))
        {
            return PaperSensorMode.Continuous;
        }

        return PaperSensorMode.Gap;
    }

    private static readonly JsonSerializerOptions LayoutJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private sealed class CarrierLayoutUiDefaults
    {
        [JsonPropertyName("allowBackTemplateSelection")]
        public bool? AllowBackTemplateSelection { get; set; }

        [JsonPropertyName("printBarcodeOnBack")]
        public bool? PrintBarcodeOnBack { get; set; }

        [JsonPropertyName("showDuplexFlipCompensation")]
        public bool? ShowDuplexFlipCompensation { get; set; }

        [JsonPropertyName("carrierDrawModeEnabled")]
        public bool? CarrierDrawModeEnabled { get; set; }

        [JsonPropertyName("savePrintImage")]
        public bool? SavePrintImage { get; set; }

        [JsonPropertyName("billAcceptorPort")]
        public string? BillAcceptorPort { get; set; }

        [JsonPropertyName("billAcceptorEnabled")]
        public bool? BillAcceptorEnabled { get; set; }

        [JsonPropertyName("appMode")]
        public string? AppMode { get; set; }
    }
}

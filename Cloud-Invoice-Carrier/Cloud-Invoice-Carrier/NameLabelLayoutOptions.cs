namespace Cloud_Invoice_Carrier;

/// <summary>姓名貼 TSPL 排版參數（標準模式與載具連帶模式可各自設定）。</summary>
internal readonly struct NameLabelLayoutOptions
{
    public double LabelWidthMm { get; init; }
    public double LabelHeightMm { get; init; }
    public int Columns { get; init; }
    public int Rows { get; init; }
    public double ColumnGapMm { get; init; }
    public double RowGapMm { get; init; }
    public double GridHeightMm { get; init; }
    public double LayoutScale { get; init; }
    public int CharSpacingPx { get; init; }
    public int FirstColumnOffsetXPx { get; init; }
    public int[] ColumnOffsetsXPx { get; init; }
    public AppEnvConfig.NameLabelPrintMode PrintMode { get; init; }
    public string TsplFont { get; init; }
    public string BitmapFontFamily { get; init; }
    public bool Rotate180 { get; init; }
    public AppEnvConfig.PaperSensorMode PaperSensorMode { get; init; }
    public int BlackMarkPostFeedSteps { get; init; }
    /// <summary>裁切前額外走紙（dots）；continuous 模式印完後先吐紙再 CUT。</summary>
    public int CutFeedBeforeCutSteps { get; init; }
}

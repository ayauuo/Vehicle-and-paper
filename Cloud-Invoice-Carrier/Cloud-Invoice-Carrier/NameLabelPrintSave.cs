using System.Globalization;
using System.Text;

namespace Cloud_Invoice_Carrier;

internal static class NameLabelPrintSave
{
    public static string? BeginSessionIfEnabled() =>
        AppEnvConfig.SavePrintImage
            ? DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture)
            : null;

    public static void SaveText(string? sessionStamp, string text, string filePrefix)
    {
        if (string.IsNullOrWhiteSpace(sessionStamp))
            return;

        try
        {
            var folder = ResolveFolder();
            var path = Path.Combine(folder, $"{filePrefix}-{sessionStamp}.txt");
            File.WriteAllText(path, text.Replace("\r\n", "\n"), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch
        {
            // 存檔失敗不可中斷列印。
        }
    }

    public static void SaveBitmap(string? sessionStamp, Bitmap bmp, string filePrefix)
    {
        if (string.IsNullOrWhiteSpace(sessionStamp))
            return;

        try
        {
            var folder = ResolveFolder();
            var path = Path.Combine(folder, $"{filePrefix}-{sessionStamp}.png");
            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
        catch
        {
            // 存檔失敗不可中斷列印。
        }
    }

    private static string ResolveFolder()
    {
        var folder = AppEnvConfig.PrintSaveFolder;
        if (string.IsNullOrWhiteSpace(folder))
            folder = @"C:\test";

        Directory.CreateDirectory(folder);
        return folder;
    }
}

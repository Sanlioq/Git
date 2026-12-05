using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace DocumentSaverLib;

/// <summary>
/// ConcreteProduct: реалізує збереження документа у форматі зображення (*.png)
/// із чітким рендерингом тексту (підтримка кирилиці та перенесення рядків).
/// </summary>
public class ImageDocumentSaver : IDocumentSaver
{
    public void Save(string fileName, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        content ??= string.Empty;

        string targetPath = fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            ? fileName
            : $"{fileName}.png";

        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        const int width = 1000;
        const int margin = 50;
        const int minHeight = 600;
        float textAreaWidth = width - margin * 2;

        using var font = new Font("Segoe UI", 14f, FontStyle.Regular, GraphicsUnit.Point);
        using var format = new StringFormat(StringFormatFlags.LineLimit)
        {
            Trimming = StringTrimming.Word
        };

        int height;
        using (var measureBmp = new Bitmap(1, 1))
        using (var measureGraphics = Graphics.FromImage(measureBmp))
        {
            measureGraphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            SizeF measured = measureGraphics.MeasureString(content, font, (int)textAreaWidth, format);
            height = Math.Max(minHeight, (int)Math.Ceiling(measured.Height) + margin * 2);
        }

        using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.White);

            using var borderPen = new Pen(Color.FromArgb(210, 215, 222), 2f);
            g.DrawRectangle(borderPen, 12, 12, width - 25, height - 25);

            var layoutRect = new RectangleF(margin, margin, textAreaWidth, height - margin * 2);
            g.DrawString(content, font, Brushes.Black, layoutRect, format);
        }

        bitmap.Save(targetPath, ImageFormat.Png);
    }
}

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Text;

namespace DocumentSaverLib;

/// <summary>
/// ConcreteProduct: реалізує збереження документа у форматі PDF (*.pdf)
/// з повною підтримкою кирилиці, перенесенням рядків і розбиттям на сторінки A4.
/// </summary>
public class PdfDocumentSaver : IDocumentSaver
{
    // A4 at 150 DPI
    private const int PageWidthPx = 1240;
    private const int PageHeightPx = 1754;
    private const int MarginPx = 90;

    // A4 in PDF points (72 DPI)
    private const int PageWidthPt = 595;
    private const int PageHeightPt = 842;

    public void Save(string fileName, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        content ??= string.Empty;

        string targetPath = fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
            ? fileName
            : $"{fileName}.pdf";

        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<byte[]> pageJpegs = RenderPagesToJpegs(content);
        byte[] pdfBytes = BuildMultiPagePdf(pageJpegs);
        File.WriteAllBytes(targetPath, pdfBytes);
    }

    private static List<byte[]> RenderPagesToJpegs(string content)
    {
        string normalized = content.Replace("\r\n", "\n").Replace("\r", "\n");
        string[] paragraphs = normalized.Split('\n');

        using var font = new Font("Segoe UI", 22f, FontStyle.Regular, GraphicsUnit.Pixel);
        float maxTextWidth = PageWidthPx - MarginPx * 2;
        float lineHeight = font.GetHeight() * 1.35f;
        int maxLinesPerPage = Math.Max(1, (int)((PageHeightPx - MarginPx * 2) / lineHeight));

        var wrappedLines = new List<string>();
        using (var measureBmp = new Bitmap(1, 1))
        using (var g = Graphics.FromImage(measureBmp))
        {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            foreach (string paragraph in paragraphs)
            {
                if (string.IsNullOrEmpty(paragraph))
                {
                    wrappedLines.Add(string.Empty);
                    continue;
                }

                WrapParagraph(g, paragraph, font, maxTextWidth, wrappedLines);
            }
        }

        if (wrappedLines.Count == 0)
        {
            wrappedLines.Add(string.Empty);
        }

        var pages = new List<byte[]>();
        ImageCodecInfo jpegCodec = ImageCodecInfo.GetImageEncoders()
            .First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 92L);

        for (int start = 0; start < wrappedLines.Count; start += maxLinesPerPage)
        {
            int count = Math.Min(maxLinesPerPage, wrappedLines.Count - start);

            using var bmp = new Bitmap(PageWidthPx, PageHeightPx, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.White);

                float y = MarginPx;
                for (int i = 0; i < count; i++)
                {
                    string line = wrappedLines[start + i];
                    if (!string.IsNullOrEmpty(line))
                    {
                        g.DrawString(line, font, Brushes.Black, MarginPx, y);
                    }
                    y += lineHeight;
                }
            }

            using var ms = new MemoryStream();
            bmp.Save(ms, jpegCodec, encoderParams);
            pages.Add(ms.ToArray());
        }

        return pages;
    }

    private static void WrapParagraph(Graphics g, string paragraph, Font font, float maxWidth, List<string> output)
    {
        string[] words = paragraph.Split(' ');
        var currentLine = new StringBuilder();

        foreach (string word in words)
        {
            string candidate = currentLine.Length == 0 ? word : $"{currentLine} {word}";
            if (g.MeasureString(candidate, font).Width <= maxWidth)
            {
                currentLine.Clear();
                currentLine.Append(candidate);
            }
            else
            {
                if (currentLine.Length > 0)
                {
                    output.Add(currentLine.ToString());
                    currentLine.Clear();
                }

                // Handle a single very long word that exceeds maxWidth
                if (g.MeasureString(word, font).Width > maxWidth)
                {
                    var chunk = new StringBuilder();
                    foreach (char ch in word)
                    {
                        chunk.Append(ch);
                        if (g.MeasureString(chunk.ToString(), font).Width > maxWidth && chunk.Length > 1)
                        {
                            chunk.Length--;
                            output.Add(chunk.ToString());
                            chunk.Clear();
                            chunk.Append(ch);
                        }
                    }
                    currentLine.Append(chunk);
                }
                else
                {
                    currentLine.Append(word);
                }
            }
        }

        output.Add(currentLine.ToString());
    }

    private static byte[] BuildMultiPagePdf(List<byte[]> pageJpegs)
    {
        using var ms = new MemoryStream();
        var offsets = new List<long> { 0 }; // Object 0

        void WriteAscii(string text)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            ms.Write(bytes, 0, bytes.Length);
        }

        WriteAscii("%PDF-1.4\n");
        ms.Write([0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A]);

        int pageCount = pageJpegs.Count;
        // Object 1: Catalog
        // Object 2: Pages
        // For each page i (0..pageCount-1):
        //   Page object:    3 + i * 3
        //   Image XObject:  4 + i * 3
        //   Content stream: 5 + i * 3

        offsets.Add(ms.Position);
        WriteAscii("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        var kidsBuilder = new StringBuilder();
        for (int i = 0; i < pageCount; i++)
        {
            if (i > 0) kidsBuilder.Append(' ');
            kidsBuilder.Append($"{3 + i * 3} 0 R");
        }

        offsets.Add(ms.Position);
        WriteAscii($"2 0 obj\n<< /Type /Pages /Kids [{kidsBuilder}] /Count {pageCount} >>\nendobj\n");

        for (int i = 0; i < pageCount; i++)
        {
            int pageObjId = 3 + i * 3;
            int imgObjId = 4 + i * 3;
            int contentObjId = 5 + i * 3;
            byte[] jpeg = pageJpegs[i];

            // Page object
            offsets.Add(ms.Position);
            WriteAscii(
                $"{pageObjId} 0 obj\n" +
                $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidthPt} {PageHeightPt}] " +
                $"/Resources << /XObject << /Im0 {imgObjId} 0 R >> >> /Contents {contentObjId} 0 R >>\n" +
                $"endobj\n");

            // Image XObject
            offsets.Add(ms.Position);
            WriteAscii(
                $"{imgObjId} 0 obj\n" +
                $"<< /Type /XObject /Subtype /Image /Width {PageWidthPx} /Height {PageHeightPx} " +
                $"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\n" +
                $"stream\n");
            ms.Write(jpeg, 0, jpeg.Length);
            WriteAscii("\nendstream\nendobj\n");

            // Content stream drawing the page image
            string drawCmd = $"q {PageWidthPt} 0 0 {PageHeightPt} 0 0 cm /Im0 Do Q\n";
            byte[] drawBytes = Encoding.ASCII.GetBytes(drawCmd);

            offsets.Add(ms.Position);
            WriteAscii($"{contentObjId} 0 obj\n<< /Length {drawBytes.Length} >>\nstream\n");
            ms.Write(drawBytes, 0, drawBytes.Length);
            WriteAscii("endstream\nendobj\n");
        }

        long xrefPosition = ms.Position;
        WriteAscii($"xref\n0 {offsets.Count}\n");
        WriteAscii("0000000000 65535 f \n");
        for (int i = 1; i < offsets.Count; i++)
        {
            WriteAscii($"{offsets[i]:D10} 00000 n \n");
        }

        WriteAscii($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xrefPosition}\n%%EOF\n");
        return ms.ToArray();
    }
}

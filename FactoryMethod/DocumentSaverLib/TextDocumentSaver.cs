using System.Text;

namespace DocumentSaverLib;

/// <summary>
/// ConcreteProduct: реалізує збереження документа у текстовому форматі (*.txt).
/// </summary>
public class TextDocumentSaver : IDocumentSaver
{
    public void Save(string fileName, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        content ??= string.Empty;

        string targetPath = fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
            ? fileName
            : $"{fileName}.txt";

        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string normalized = content.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", Environment.NewLine);
        File.WriteAllText(targetPath, normalized, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}

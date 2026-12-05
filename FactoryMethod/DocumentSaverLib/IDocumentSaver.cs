namespace DocumentSaverLib;

/// <summary>
/// Product (інтерфейс): визначає спільний метод збереження документа.
/// </summary>
public interface IDocumentSaver
{
    void Save(string fileName, string content);
}

namespace DocumentSaverLib;

/// <summary>
/// Client (МенеджерДокументів): зберігає документи в обраному форматі за допомогою переданої фабрики.
/// </summary>
public class DocumentManager
{
    private DocumentSaverFactory factory;

    public DocumentManager(DocumentSaverFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        this.factory = factory;
    }

    public void SetFactory(DocumentSaverFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        this.factory = factory;
    }

    public void SaveDocument(string fileName, string content)
    {
        IDocumentSaver saver = factory.CreateSaver();
        saver.Save(fileName, content);
    }
}

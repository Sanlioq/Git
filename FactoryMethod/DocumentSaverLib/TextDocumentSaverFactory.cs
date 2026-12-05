namespace DocumentSaverLib;

/// <summary>
/// ConcreteCreator: створює об'єкт збереження документа у текстовому форматі (*.txt).
/// </summary>
public class TextDocumentSaverFactory : DocumentSaverFactory
{
    public override IDocumentSaver CreateSaver()
    {
        return new TextDocumentSaver();
    }
}

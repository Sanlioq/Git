namespace DocumentSaverLib;

/// <summary>
/// ConcreteCreator: створює об'єкт збереження документа у форматі PDF (*.pdf).
/// </summary>
public class PdfDocumentSaverFactory : DocumentSaverFactory
{
    public override IDocumentSaver CreateSaver()
    {
        return new PdfDocumentSaver();
    }
}

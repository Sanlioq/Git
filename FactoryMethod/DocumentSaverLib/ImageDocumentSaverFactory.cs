namespace DocumentSaverLib;

/// <summary>
/// ConcreteCreator: створює об'єкт збереження документа у форматі зображення.
/// </summary>
public class ImageDocumentSaverFactory : DocumentSaverFactory
{
    public override IDocumentSaver CreateSaver()
    {
        return new ImageDocumentSaver();
    }
}

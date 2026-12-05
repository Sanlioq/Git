namespace DocumentSaverLib;

/// <summary>
/// Creator: абстрактний клас фабрики, що оголошує фабричний метод CreateSaver().
/// </summary>
public abstract class DocumentSaverFactory
{
    public abstract IDocumentSaver CreateSaver();
}

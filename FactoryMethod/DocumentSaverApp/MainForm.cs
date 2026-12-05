using System.Diagnostics;
using DocumentSaverLib;

namespace DocumentSaverApp;

public partial class MainForm : Form
{
    private readonly DocumentManager _documentManager;
    private string? _lastSavedFilePath;

    public MainForm()
    {
        InitializeComponent();
        _documentManager = new DocumentManager(new TextDocumentSaverFactory());
    }

    private void FormatRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true })
        {
            _documentManager.SetFactory(CreateSelectedFactory());
        }
    }

    private DocumentSaverFactory CreateSelectedFactory()
    {
        if (rbPdf.Checked)
        {
            return new PdfDocumentSaverFactory();
        }

        if (rbImage.Checked)
        {
            return new ImageDocumentSaverFactory();
        }

        return new TextDocumentSaverFactory();
    }

    private (string Filter, string DefaultExt) GetSelectedFormatInfo()
    {
        if (rbPdf.Checked)
        {
            return ("PDF документи (*.pdf)|*.pdf", "pdf");
        }

        if (rbImage.Checked)
        {
            return ("Зображення PNG (*.png)|*.png", "png");
        }

        return ("Текстові файли (*.txt)|*.txt", "txt");
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var (filter, defaultExt) = GetSelectedFormatInfo();

        using var dialog = new SaveFileDialog
        {
            Title = "Зберегти документ",
            Filter = filter,
            DefaultExt = defaultExt,
            AddExtension = true,
            FileName = $"document.{defaultExt}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _documentManager.SetFactory(CreateSelectedFactory());
            _documentManager.SaveDocument(dialog.FileName, txtContent.Text);

            _lastSavedFilePath = dialog.FileName;
            btnOpenLast.Enabled = true;

            MessageBox.Show(
                this,
                $"Документ успішно збережено:\n{_lastSavedFilePath}",
                "Збереження завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Помилка під час збереження документа:\n{ex.Message}",
                "Помилка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BtnOpenLast_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_lastSavedFilePath) || !File.Exists(_lastSavedFilePath))
        {
            MessageBox.Show(
                this,
                "Файл не знайдено.",
                "Увага",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = _lastSavedFilePath,
            UseShellExecute = true
        });
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtContent.Clear();
        txtContent.Focus();
    }
}

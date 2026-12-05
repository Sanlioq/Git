#nullable enable
namespace DocumentSaverApp;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblContent = null!;
    private TextBox txtContent = null!;
    private Label lblFormat = null!;
    private RadioButton rbText = null!;
    private RadioButton rbPdf = null!;
    private RadioButton rbImage = null!;
    private Button btnSave = null!;
    private Button btnOpenLast = null!;
    private Button btnClear = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblContent = new Label();
        txtContent = new TextBox();
        lblFormat = new Label();
        rbText = new RadioButton();
        rbPdf = new RadioButton();
        rbImage = new RadioButton();
        btnSave = new Button();
        btnOpenLast = new Button();
        btnClear = new Button();

        SuspendLayout();

        // lblContent
        lblContent.AutoSize = true;
        lblContent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblContent.Location = new Point(16, 14);
        lblContent.Name = "lblContent";
        lblContent.Size = new Size(135, 19);
        lblContent.TabIndex = 0;
        lblContent.Text = "Вміст документа:";

        // txtContent
        txtContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtContent.Font = new Font("Consolas", 10.5F);
        txtContent.Location = new Point(16, 38);
        txtContent.Multiline = true;
        txtContent.Name = "txtContent";
        txtContent.ScrollBars = ScrollBars.Both;
        txtContent.Size = new Size(652, 200);
        txtContent.TabIndex = 1;
        txtContent.Text = "Factory Method Pattern Demo\r\nДокумент збережено за допомогою DocumentManager та DocumentSaverLib.dll.\r\nПідтримувані формати: TXT, PDF, PNG.";

        // lblFormat
        lblFormat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblFormat.AutoSize = true;
        lblFormat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFormat.Location = new Point(16, 250);
        lblFormat.Name = "lblFormat";
        lblFormat.Size = new Size(148, 19);
        lblFormat.TabIndex = 2;
        lblFormat.Text = "Формат збереження:";

        // rbText
        rbText.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        rbText.AutoSize = true;
        rbText.Checked = true;
        rbText.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        rbText.Location = new Point(20, 276);
        rbText.Name = "rbText";
        rbText.Size = new Size(210, 21);
        rbText.TabIndex = 3;
        rbText.TabStop = true;
        rbText.Text = "Текстовий документ (*.txt)";
        rbText.UseVisualStyleBackColor = true;
        rbText.CheckedChanged += FormatRadio_CheckedChanged;

        // rbPdf
        rbPdf.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        rbPdf.AutoSize = true;
        rbPdf.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        rbPdf.Location = new Point(20, 301);
        rbPdf.Name = "rbPdf";
        rbPdf.Size = new Size(190, 21);
        rbPdf.TabIndex = 4;
        rbPdf.Text = "Документ PDF (*.pdf)";
        rbPdf.UseVisualStyleBackColor = true;
        rbPdf.CheckedChanged += FormatRadio_CheckedChanged;

        // rbImage
        rbImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        rbImage.AutoSize = true;
        rbImage.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        rbImage.Location = new Point(20, 326);
        rbImage.Name = "rbImage";
        rbImage.Size = new Size(190, 21);
        rbImage.TabIndex = 5;
        rbImage.Text = "Зображення (*.png)";
        rbImage.UseVisualStyleBackColor = true;
        rbImage.CheckedChanged += FormatRadio_CheckedChanged;

        // btnSave
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSave.BackColor = Color.White;
        btnSave.FlatAppearance.BorderColor = Color.Black;
        btnSave.FlatAppearance.BorderSize = 1;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F);
        btnSave.ForeColor = Color.Black;
        btnSave.Location = new Point(16, 360);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(210, 38);
        btnSave.TabIndex = 6;
        btnSave.Text = "Зберегти документ...";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;

        // btnOpenLast
        btnOpenLast.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenLast.BackColor = Color.White;
        btnOpenLast.Enabled = false;
        btnOpenLast.FlatAppearance.BorderColor = Color.Black;
        btnOpenLast.FlatAppearance.BorderSize = 1;
        btnOpenLast.FlatStyle = FlatStyle.Flat;
        btnOpenLast.Font = new Font("Segoe UI", 9.5F);
        btnOpenLast.ForeColor = Color.Black;
        btnOpenLast.Location = new Point(236, 360);
        btnOpenLast.Name = "btnOpenLast";
        btnOpenLast.Size = new Size(210, 38);
        btnOpenLast.TabIndex = 7;
        btnOpenLast.Text = "Відкрити останній файл";
        btnOpenLast.UseVisualStyleBackColor = false;
        btnOpenLast.Click += BtnOpenLast_Click;

        // btnClear
        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClear.BackColor = Color.White;
        btnClear.FlatAppearance.BorderColor = Color.Black;
        btnClear.FlatAppearance.BorderSize = 1;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F);
        btnClear.ForeColor = Color.Black;
        btnClear.Location = new Point(538, 360);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(130, 38);
        btnClear.TabIndex = 8;
        btnClear.Text = "Очистити";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += BtnClear_Click;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(684, 414);
        Controls.Add(btnClear);
        Controls.Add(btnOpenLast);
        Controls.Add(btnSave);
        Controls.Add(rbImage);
        Controls.Add(rbPdf);
        Controls.Add(rbText);
        Controls.Add(lblFormat);
        Controls.Add(txtContent);
        Controls.Add(lblContent);
        MinimumSize = new Size(620, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Менеджер документів — Патерн «Фабричний метод»";

        ResumeLayout(false);
        PerformLayout();
    }
}

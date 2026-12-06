using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SingletonLibrary;

namespace PharmacyApp
{
    public class DocumentsForm : Form
    {
        private readonly DbManager _dbManager;
        private readonly DocumentSaver _documentSaver;
        private readonly Logger _logger;

        private readonly ListBox lstDocuments;
        private readonly TextBox txtContent;
        private readonly Button btnRefresh;
        private readonly Button btnGenerateReport;
        private readonly Label lblInfo;

        public DocumentsForm()
        {
            _dbManager = DbManager.GetInstance();
            _documentSaver = DocumentSaver.GetInstance();
            _logger = Logger.GetInstance();

            Text = $"Документи - DocumentSaver ID: {_documentSaver.InstanceId} | Logger ID: {_logger.InstanceId}";
            ClientSize = new Size(720, 490);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(new Label
            {
                Text = "Збережені документи (включаючи лог-файл):",
                Location = new Point(12, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            lstDocuments = new ListBox
            {
                Location = new Point(12, 38),
                Size = new Size(260, 355),
                Font = new Font("Segoe UI", 9)
            };
            lstDocuments.SelectedIndexChanged += LstDocuments_SelectedIndexChanged;

            txtContent = new TextBox
            {
                Location = new Point(284, 38),
                Size = new Size(424, 355),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9)
            };

            btnRefresh = new Button
            {
                Text = "Оновити список",
                Location = new Point(12, 404),
                Size = new Size(260, 36),
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (s, e) => LoadDocuments();

            btnGenerateReport = new Button
            {
                Text = "Згенерувати звіт по залишкам",
                Location = new Point(284, 404),
                Size = new Size(424, 36),
                BackColor = Color.FromArgb(230, 145, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.Click += BtnGenerateReport_Click;

            lblInfo = new Label
            {
                Location = new Point(12, 452),
                Size = new Size(696, 26),
                Font = new Font("Consolas", 8.5f),
                ForeColor = Color.DimGray,
                Text = $"DocumentSaver ID={_documentSaver.InstanceId} | Logger.DocumentSaver ID={_logger.DocumentSaver.InstanceId} | Папка: {_documentSaver.DocumentsFolder}"
            };

            Controls.AddRange(new Control[]
            {
                lstDocuments,
                txtContent,
                btnRefresh,
                btnGenerateReport,
                lblInfo
            });

            _logger.Log("DocumentsForm", "Форму документів відкрито");
            LoadDocuments();
        }

        private void LstDocuments_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstDocuments.SelectedItem is string fileName)
            {
                txtContent.Text = _documentSaver.ReadDocument(fileName);
                _logger.Log("DocumentsForm", $"Переглянуто документ: {fileName}");
            }
        }

        private void LoadDocuments()
        {
            string? selected = lstDocuments.SelectedItem as string;
            lstDocuments.Items.Clear();
            foreach (var doc in _documentSaver.GetAllDocuments())
            {
                lstDocuments.Items.Add(doc);
            }

            if (selected != null && lstDocuments.Items.Contains(selected))
            {
                lstDocuments.SelectedItem = selected;
            }
        }

        private void BtnGenerateReport_Click(object? sender, EventArgs e)
        {
            var medicines = _dbManager.GetAllMedicines();
            var sb = new StringBuilder();
            sb.AppendLine($"{"Назва",-22} | {"Виробник",-16} | {"Ціна",8} | {"Залишок",7} | Термін");
            sb.AppendLine(new string('-', 76));
            foreach (var m in medicines)
            {
                sb.AppendLine($"{m.Name,-22} | {m.Manufacturer,-16} | {m.Price,8:F2} | {m.Quantity,7} | {m.ExpiryDate:dd.MM.yyyy}");
            }
            sb.AppendLine($"\nВсього позицій: {medicines.Count}");

            string path = _documentSaver.SaveReport("Залишки медикаментів", sb.ToString());
            _logger.Log("DocumentsForm", $"Згенеровано звіт залишків: {Path.GetFileName(path)}");
            LoadDocuments();
            MessageBox.Show($"Звіт збережено: {path}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

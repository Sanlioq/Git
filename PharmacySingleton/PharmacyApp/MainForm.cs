using System;
using System.Drawing;
using System.Windows.Forms;
using SingletonLibrary;

namespace PharmacyApp
{
    public class MainForm : Form
    {
        private readonly DbManager _dbManager;
        private readonly DocumentSaver _documentSaver;
        private readonly Logger _logger;

        private readonly Label lblTitle;
        private readonly Label lblSingletonInfo;
        private readonly Button btnMedicines;
        private readonly Button btnSales;
        private readonly Button btnDocuments;
        private readonly Button btnLog;

        public MainForm()
        {
            _dbManager = DbManager.GetInstance();
            _documentSaver = DocumentSaver.GetInstance();
            _logger = Logger.GetInstance();

            Text = "Аптека - Головне меню";
            ClientSize = new Size(540, 485);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "Автоматизація роботи аптеки",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(500, 38),
                Location = new Point(20, 14),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSingletonInfo = new Label
            {
                Font = new Font("Consolas", 9.5f),
                Location = new Point(20, 62),
                Size = new Size(500, 148),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 247, 255),
                Padding = new Padding(10, 8, 10, 8)
            };

            btnMedicines = new Button
            {
                Text = "Управління медикаментами",
                Location = new Point(20, 226),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 11.5f),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnMedicines.FlatAppearance.BorderSize = 0;
            btnMedicines.Click += (s, e) =>
            {
                _logger.Log("MainForm", "Відкрито форму \"Медикаменти\"");
                using var form = new MedicinesForm();
                form.ShowDialog(this);
                UpdateSingletonInfo();
            };

            btnSales = new Button
            {
                Text = "Продаж медикаментів",
                Location = new Point(20, 286),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 11.5f),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSales.FlatAppearance.BorderSize = 0;
            btnSales.Click += (s, e) =>
            {
                _logger.Log("MainForm", "Відкрито форму \"Продаж\"");
                using var form = new SalesForm();
                form.ShowDialog(this);
                UpdateSingletonInfo();
            };

            btnDocuments = new Button
            {
                Text = "Документи (чеки, звіти, лог)",
                Location = new Point(20, 346),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 11.5f),
                BackColor = Color.FromArgb(230, 145, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDocuments.FlatAppearance.BorderSize = 0;
            btnDocuments.Click += (s, e) =>
            {
                _logger.Log("MainForm", "Відкрито форму \"Документи\"");
                using var form = new DocumentsForm();
                form.ShowDialog(this);
                UpdateSingletonInfo();
            };

            btnLog = new Button
            {
                Text = "Журнал подій (Logger)",
                Location = new Point(20, 406),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 11.5f),
                BackColor = Color.FromArgb(110, 118, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLog.FlatAppearance.BorderSize = 0;
            btnLog.Click += (s, e) =>
            {
                _logger.Log("MainForm", "Відкрито форму \"Журнал подій\"");
                using var form = new LogForm();
                form.ShowDialog(this);
                UpdateSingletonInfo();
            };

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSingletonInfo,
                btnMedicines,
                btnSales,
                btnDocuments,
                btnLog
            });

            UpdateSingletonInfo();
            _logger.Log("MainForm", "Головну форму завантажено");
        }

        private void UpdateSingletonInfo()
        {
            bool dbLinkedToLogger = ReferenceEquals(_dbManager.Logger, _logger);
            bool loggerLinkedToSaver = ReferenceEquals(_logger.DocumentSaver, _documentSaver);
            string linksStatus = (dbLinkedToLogger && loggerLinkedToSaver) ? "Так" : "Ні";

            lblSingletonInfo.Text =
                $"Єдині екземпляри Singleton (InstanceId):\r\n\r\n" +
                $"  DbManager     = {_dbManager.InstanceId}\r\n" +
                $"  Logger        = {_logger.InstanceId} (у DbManager: {_dbManager.Logger.InstanceId})\r\n" +
                $"  DocumentSaver = {_documentSaver.InstanceId} (у Logger: {_logger.DocumentSaver.InstanceId})\r\n\r\n" +
                $"  Зв'язок DbManager -> Logger -> DocumentSaver: {linksStatus}";
        }
    }
}

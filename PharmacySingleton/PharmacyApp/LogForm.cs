using System;
using System.Drawing;
using System.Windows.Forms;
using SingletonLibrary;

namespace PharmacyApp
{
    public class LogForm : Form
    {
        private readonly Logger _logger;
        private readonly DocumentSaver _documentSaver;

        private readonly TextBox txtLog;
        private readonly Button btnLoadFileLog;
        private readonly Button btnLoadSessionLog;
        private readonly Label lblInfo;

        public LogForm()
        {
            _logger = Logger.GetInstance();
            _documentSaver = DocumentSaver.GetInstance();

            Text = $"Журнал подій - Logger ID: {_logger.InstanceId} | DocumentSaver ID: {_documentSaver.InstanceId}";
            ClientSize = new Size(720, 490);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(new Label
            {
                Text = "Журнал подій (Logger зберігає записи через DocumentSaver):",
                Location = new Point(12, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            txtLog = new TextBox
            {
                Location = new Point(12, 38),
                Size = new Size(696, 355),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9)
            };

            btnLoadFileLog = new Button
            {
                Text = "Повний лог із файлу",
                Location = new Point(12, 404),
                Size = new Size(340, 36),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLoadFileLog.FlatAppearance.BorderSize = 0;
            btnLoadFileLog.Click += (s, e) => LoadFileLog();

            btnLoadSessionLog = new Button
            {
                Text = "Записи поточної сесії (GetLog)",
                Location = new Point(368, 404),
                Size = new Size(340, 36),
                FlatStyle = FlatStyle.Flat
            };
            btnLoadSessionLog.Click += (s, e) => LoadSessionLog();

            lblInfo = new Label
            {
                Location = new Point(12, 452),
                Size = new Size(696, 26),
                Font = new Font("Consolas", 8.5f),
                ForeColor = Color.DimGray,
                Text = $"Logger ID={_logger.InstanceId} | Logger.DocumentSaver ID={_logger.DocumentSaver.InstanceId} | Файл: {_logger.LogFilePath}"
            };

            Controls.AddRange(new Control[]
            {
                txtLog,
                btnLoadFileLog,
                btnLoadSessionLog,
                lblInfo
            });

            _logger.Log("LogForm", "Форму журналу подій відкрито");
            LoadFileLog();
        }

        private void LoadFileLog()
        {
            txtLog.Text = _logger.ReadLog();
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void LoadSessionLog()
        {
            txtLog.Text = string.Join(Environment.NewLine, _logger.GetLog());
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using SingletonLibrary;

namespace PharmacyApp
{
    public class SalesForm : Form
    {
        private readonly DbManager _dbManager;
        private readonly DocumentSaver _documentSaver;
        private readonly Logger _logger;

        private readonly ComboBox cmbMedicine;
        private readonly TextBox txtQuantity;
        private readonly Label lblPrice;
        private readonly Label lblTotal;
        private readonly Button btnSell;
        private readonly DataGridView dgvSales;
        private readonly Label lblInfo;
        private List<Medicine> _medicines;

        public SalesForm()
        {
            _dbManager = DbManager.GetInstance();
            _documentSaver = DocumentSaver.GetInstance();
            _logger = Logger.GetInstance();
            _medicines = new List<Medicine>();

            Text = $"Продаж - DbManager ID: {_dbManager.InstanceId} | DocumentSaver ID: {_documentSaver.InstanceId}";
            ClientSize = new Size(680, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int y = 14;
            Controls.Add(new Label
            {
                Text = "Оберіть медикамент:",
                Location = new Point(12, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            });

            y += 26;
            cmbMedicine = new ComboBox
            {
                Location = new Point(12, y),
                Size = new Size(656, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbMedicine.SelectedIndexChanged += CmbMedicine_Changed;

            y += 38;
            Controls.Add(new Label
            {
                Text = "Кількість:",
                Location = new Point(12, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            });

            txtQuantity = new TextBox
            {
                Location = new Point(110, y),
                Size = new Size(90, 26),
                Font = new Font("Segoe UI", 10),
                Text = "1"
            };
            txtQuantity.TextChanged += (s, e) => UpdateTotal();

            lblPrice = new Label
            {
                Text = "Ціна: -",
                Location = new Point(225, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            lblTotal = new Label
            {
                Text = "Сума: -",
                Location = new Point(420, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            y += 40;
            btnSell = new Button
            {
                Text = "Продати та зберегти чек",
                Location = new Point(12, y),
                Size = new Size(656, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSell.FlatAppearance.BorderSize = 0;
            btnSell.Click += BtnSell_Click;

            y += 52;
            Controls.Add(new Label
            {
                Text = "Історія продажів:",
                Location = new Point(12, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            y += 26;
            dgvSales = new DataGridView
            {
                Location = new Point(12, y),
                Size = new Size(656, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvSales.Columns.Add("Id", "ID");
            dgvSales.Columns.Add("Medicine", "Медикамент");
            dgvSales.Columns.Add("Qty", "Кількість");
            dgvSales.Columns.Add("Total", "Сума (грн)");
            dgvSales.Columns.Add("Date", "Дата");
            if (dgvSales.Columns["Id"] is DataGridViewColumn idCol)
            {
                idCol.FillWeight = 35;
            }

            lblInfo = new Label
            {
                Location = new Point(12, 484),
                Size = new Size(656, 24),
                Font = new Font("Consolas", 8.8f),
                ForeColor = Color.DimGray,
                Text = $"DbManager ID={_dbManager.InstanceId} | Logger ID={_logger.InstanceId} | DocumentSaver ID={_documentSaver.InstanceId}"
            };

            Controls.AddRange(new Control[]
            {
                cmbMedicine,
                txtQuantity,
                lblPrice,
                lblTotal,
                btnSell,
                dgvSales,
                lblInfo
            });

            _logger.Log("SalesForm", "Форму продажів відкрито");
            LoadMedicines();
            LoadSales();
        }

        private void LoadMedicines()
        {
            _medicines = _dbManager.GetAllMedicines();
            cmbMedicine.Items.Clear();
            foreach (var m in _medicines)
            {
                cmbMedicine.Items.Add($"{m.Name} (залишок: {m.Quantity}, ціна: {m.Price:F2} грн)");
            }

            if (cmbMedicine.Items.Count > 0)
            {
                cmbMedicine.SelectedIndex = 0;
            }
            else
            {
                lblPrice.Text = "Ціна: -";
                lblTotal.Text = "Сума: -";
            }
        }

        private void LoadSales()
        {
            dgvSales.Rows.Clear();
            foreach (var s in _dbManager.GetAllSales())
            {
                dgvSales.Rows.Add(
                    s.Id,
                    s.MedicineName,
                    s.Quantity,
                    s.TotalPrice.ToString("F2", CultureInfo.InvariantCulture),
                    s.SaleDate);
            }
        }

        private void CmbMedicine_Changed(object? sender, EventArgs e)
        {
            if (cmbMedicine.SelectedIndex >= 0 && cmbMedicine.SelectedIndex < _medicines.Count)
            {
                lblPrice.Text = $"Ціна: {_medicines[cmbMedicine.SelectedIndex].Price:F2} грн";
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            if (cmbMedicine.SelectedIndex >= 0
                && cmbMedicine.SelectedIndex < _medicines.Count
                && int.TryParse(txtQuantity.Text.Trim(), out int qty)
                && qty > 0)
            {
                double total = _medicines[cmbMedicine.SelectedIndex].Price * qty;
                lblTotal.Text = $"Сума: {total:F2} грн";
            }
            else
            {
                lblTotal.Text = "Сума: -";
            }
        }

        private void BtnSell_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbMedicine.SelectedIndex < 0 || cmbMedicine.SelectedIndex >= _medicines.Count)
                {
                    MessageBox.Show("Немає доступних медикаментів для продажу.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var med = _medicines[cmbMedicine.SelectedIndex];
                if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty <= 0 || qty > med.Quantity)
                {
                    MessageBox.Show("Невірна кількість або недостатньо на складі!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double total = med.Price * qty;

                _dbManager.AddSale(med.Name, qty, total);
                _dbManager.ReduceMedicineQuantity(med.Id, qty);
                string receiptPath = _documentSaver.SaveReceipt(med.Name, qty, total);
                _logger.Log("SalesForm", $"Чек збережено через DocumentSaver: {Path.GetFileName(receiptPath)}");

                LoadMedicines();
                LoadSales();
                MessageBox.Show($"Продаж здійснено!\nЧек збережено: {receiptPath}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Log("SalesForm", $"Помилка продажу: {ex.Message}");
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

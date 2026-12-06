using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SingletonLibrary;

namespace PharmacyApp
{
    public class MedicinesForm : Form
    {
        private readonly DbManager _dbManager;
        private readonly Logger _logger;

        private readonly DataGridView dgv;
        private readonly TextBox txtName;
        private readonly TextBox txtManufacturer;
        private readonly TextBox txtPrice;
        private readonly TextBox txtQuantity;
        private readonly DateTimePicker dtpExpiry;
        private readonly Button btnAdd;
        private readonly Button btnUpdate;
        private readonly Button btnDelete;
        private readonly Button btnRefresh;
        private readonly Label lblInfo;

        public MedicinesForm()
        {
            _dbManager = DbManager.GetInstance();
            _logger = Logger.GetInstance();

            Text = $"Медикаменти - DbManager ID: {_dbManager.InstanceId} | Logger ID: {_logger.InstanceId}";
            ClientSize = new Size(780, 535);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            dgv = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(756, 275),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Name", "Назва");
            dgv.Columns.Add("Manufacturer", "Виробник");
            dgv.Columns.Add("Price", "Ціна (грн)");
            dgv.Columns.Add("Quantity", "Кількість");
            dgv.Columns.Add("ExpiryDate", "Термін придатності");
            if (dgv.Columns["Id"] is DataGridViewColumn idCol)
            {
                idCol.FillWeight = 35;
            }
            dgv.SelectionChanged += Dgv_SelectionChanged;

            int y = 300;
            Controls.Add(new Label { Text = "Назва:", Location = new Point(12, y + 3), AutoSize = true });
            txtName = new TextBox { Location = new Point(120, y), Size = new Size(240, 25) };

            y += 34;
            Controls.Add(new Label { Text = "Виробник:", Location = new Point(12, y + 3), AutoSize = true });
            txtManufacturer = new TextBox { Location = new Point(120, y), Size = new Size(240, 25) };

            y += 34;
            Controls.Add(new Label { Text = "Ціна (грн):", Location = new Point(12, y + 3), AutoSize = true });
            txtPrice = new TextBox { Location = new Point(120, y), Size = new Size(240, 25) };

            y += 34;
            Controls.Add(new Label { Text = "Кількість:", Location = new Point(12, y + 3), AutoSize = true });
            txtQuantity = new TextBox { Location = new Point(120, y), Size = new Size(240, 25) };

            y += 34;
            Controls.Add(new Label { Text = "Термін до:", Location = new Point(12, y + 3), AutoSize = true });
            dtpExpiry = new DateTimePicker
            {
                Location = new Point(120, y),
                Size = new Size(240, 25),
                Format = DateTimePickerFormat.Short
            };

            btnAdd = new Button
            {
                Text = "Додати",
                Location = new Point(390, 300),
                Size = new Size(120, 36),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button
            {
                Text = "Оновити",
                Location = new Point(520, 300),
                Size = new Size(120, 36),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button
            {
                Text = "Видалити",
                Location = new Point(650, 300),
                Size = new Size(118, 36),
                BackColor = Color.FromArgb(220, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button
            {
                Text = "Оновити список",
                Location = new Point(390, 348),
                Size = new Size(378, 36),
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (s, e) => LoadData();

            lblInfo = new Label
            {
                Location = new Point(12, 495),
                Size = new Size(756, 28),
                Font = new Font("Consolas", 9),
                ForeColor = Color.DimGray,
                Text = $"DbManager ID = {_dbManager.InstanceId}  |  Logger ID = {_logger.InstanceId}  |  DbManager.Logger ID = {_dbManager.Logger.InstanceId}"
            };

            Controls.AddRange(new Control[]
            {
                dgv,
                txtName,
                txtManufacturer,
                txtPrice,
                txtQuantity,
                dtpExpiry,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnRefresh,
                lblInfo
            });

            _logger.Log("MedicinesForm", "Форму медикаментів відкрито");
            LoadData();
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            var medicines = _dbManager.GetAllMedicines();
            foreach (var m in medicines)
            {
                dgv.Rows.Add(
                    m.Id,
                    m.Name,
                    m.Manufacturer,
                    m.Price.ToString("F2", CultureInfo.InvariantCulture),
                    m.Quantity,
                    m.ExpiryDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
            }
        }

        private bool TryReadInput(out string name, out string manufacturer, out double price, out int quantity)
        {
            name = txtName.Text.Trim();
            manufacturer = txtManufacturer.Text.Trim();
            price = 0;
            quantity = 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(manufacturer))
            {
                MessageBox.Show("Вкажіть назву та виробника медикаменту.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string normalizedPrice = txtPrice.Text.Trim().Replace(',', '.');
            if (!double.TryParse(normalizedPrice, NumberStyles.Float, CultureInfo.InvariantCulture, out price) || price <= 0)
            {
                MessageBox.Show("Введіть коректну додатну ціну.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity) || quantity < 0)
            {
                MessageBox.Show("Введіть коректну кількість (0 або більше).", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow != null && dgv.CurrentRow.Index >= 0)
            {
                txtName.Text = dgv.CurrentRow.Cells["Name"].Value?.ToString() ?? string.Empty;
                txtManufacturer.Text = dgv.CurrentRow.Cells["Manufacturer"].Value?.ToString() ?? string.Empty;
                txtPrice.Text = dgv.CurrentRow.Cells["Price"].Value?.ToString() ?? string.Empty;
                txtQuantity.Text = dgv.CurrentRow.Cells["Quantity"].Value?.ToString() ?? string.Empty;

                string expiryText = dgv.CurrentRow.Cells["ExpiryDate"].Value?.ToString() ?? string.Empty;
                if (DateTime.TryParseExact(expiryText, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    dtpExpiry.Value = dt;
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!TryReadInput(out string name, out string manufacturer, out double price, out int quantity))
                {
                    return;
                }

                _dbManager.AddMedicine(name, manufacturer, price, quantity, dtpExpiry.Value);
                LoadData();
                MessageBox.Show("Медикамент додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Log("MedicinesForm", $"Помилка додавання медикаменту: {ex.Message}");
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgv.CurrentRow == null)
                {
                    return;
                }

                if (!TryReadInput(out string name, out string manufacturer, out double price, out int quantity))
                {
                    return;
                }

                int id = int.Parse(dgv.CurrentRow.Cells["Id"].Value?.ToString() ?? "0");
                _dbManager.UpdateMedicine(id, name, manufacturer, price, quantity, dtpExpiry.Value);
                LoadData();
                MessageBox.Show("Медикамент оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Log("MedicinesForm", $"Помилка оновлення медикаменту: {ex.Message}");
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgv.CurrentRow == null)
                {
                    return;
                }

                int id = int.Parse(dgv.CurrentRow.Cells["Id"].Value?.ToString() ?? "0");
                string name = dgv.CurrentRow.Cells["Name"].Value?.ToString() ?? string.Empty;

                if (MessageBox.Show($"Видалити \"{name}\"?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _dbManager.DeleteMedicine(id);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                _logger.Log("MedicinesForm", $"Помилка видалення медикаменту: {ex.Message}");
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

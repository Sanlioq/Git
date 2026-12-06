using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TableAdapter
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView = null!;
        private ITableStorage storage = null!;

        private RadioButton rbText = null!;
        private RadioButton rbBinary = null!;
        private TextBox txtNewColName = null!;
        private TextBox txtRowId = null!;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomUI();

            SetStorage(new TextFileTableAdapter(new TextFileStorage()));
            FillSampleData();
        }

        public void SetStorage(ITableStorage s)
        {
            storage = s;
        }

        public void SaveTable(string path)
        {
            dataGridView.EndEdit();
            storage.Save(dataGridView, path);
        }

        public void LoadTable(string path)
        {
            storage.Load(dataGridView, path);
        }

        private void InitializeCustomUI()
        {
            this.Text = "Патерн Адаптер: Збереження та завантаження DataGridView";
            this.Size = new Size(1000, 520);
            this.MinimumSize = new Size(1000, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            Font boldFont = new Font("Arial", 9.5f, FontStyle.Bold);

            Label lblTable = new Label() { Text = "Таблиця даних (DataGridView):", Location = new Point(15, 15), AutoSize = true, Font = boldFont };

            dataGridView = new DataGridView()
            {
                Location = new Point(15, 38),
                Size = new Size(600, 320),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                BackgroundColor = Color.White,
                RowHeadersWidth = 35
            };

            txtNewColName = new TextBox() { Location = new Point(15, 370), Width = 240, PlaceholderText = "Назва стовпця..." };

            Button btnAddCol = new Button() { Text = "+ Додати стовпець", Location = new Point(262, 368), Width = 172, Height = 27 };
            btnAddCol.Click += BtnAddCol_Click;

            Button btnRemoveCol = new Button() { Text = "- Видалити стовпець", Location = new Point(440, 368), Width = 175, Height = 27 };
            btnRemoveCol.Click += BtnRemoveCol_Click;

            txtRowId = new TextBox() { Location = new Point(15, 405), Width = 240, PlaceholderText = "ID рядка для видалення..." };

            Button btnAddRow = new Button() { Text = "+ Додати рядок", Location = new Point(262, 403), Width = 172, Height = 27 };
            btnAddRow.Click += BtnAddRow_Click;

            Button btnRemoveRow = new Button() { Text = "- Видалити за ID", Location = new Point(440, 403), Width = 175, Height = 27 };
            btnRemoveRow.Click += BtnRemoveRow_Click;

            Button btnFillSample = new Button() { Text = "Тестові дані", Location = new Point(15, 438), Width = 295, Height = 28 };
            btnFillSample.Click += (s, e) => FillSampleData();

            Button btnClearTable = new Button() { Text = "Очистити таблицю", Location = new Point(320, 438), Width = 295, Height = 28 };
            btnClearTable.Click += BtnClearTable_Click;

            GroupBox grpFormat = new GroupBox() { Text = "1. Вибір адаптера (формат файлу)", Location = new Point(630, 38), Size = new Size(340, 95) };

            rbText = new RadioButton() { Text = "Текстовий файл (.txt) — TextFileTableAdapter", Location = new Point(15, 28), AutoSize = true, Checked = true };
            rbText.CheckedChanged += Format_CheckedChanged;

            rbBinary = new RadioButton() { Text = "Бінарний файл (.bin) — BinaryFileTableAdapter", Location = new Point(15, 58), AutoSize = true };
            rbBinary.CheckedChanged += Format_CheckedChanged;

            grpFormat.Controls.AddRange(new Control[] { rbText, rbBinary });

            GroupBox grpActions = new GroupBox() { Text = "2. Операції через інтерфейс ITableStorage", Location = new Point(630, 148), Size = new Size(340, 120) };

            Button btnSave = new Button() { Text = "Save() — Зберегти таблицю у файл", Location = new Point(15, 26), Width = 310, Height = 38, Font = boldFont };
            btnSave.Click += BtnSave_Click;

            Button btnLoad = new Button() { Text = "Load() — Завантажити з файлу в таблицю", Location = new Point(15, 72), Width = 310, Height = 38, Font = boldFont };
            btnLoad.Click += BtnLoad_Click;

            grpActions.Controls.AddRange(new Control[] { btnSave, btnLoad });

            this.Controls.AddRange(new Control[]
            {
                lblTable, dataGridView, txtNewColName, btnAddCol, btnRemoveCol, txtRowId, btnAddRow, btnRemoveRow, btnFillSample, btnClearTable,
                grpFormat, grpActions
            });
        }

        private void Format_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked)
            {
                return;
            }

            if (rbText.Checked)
            {
                SetStorage(new TextFileTableAdapter(new TextFileStorage()));
            }
            else if (rbBinary.Checked)
            {
                SetStorage(new BinaryFileTableAdapter(new BinaryFileStorage()));
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (dataGridView.Columns.Count == 0)
            {
                MessageBox.Show("Таблиця порожня — немає стовпців для збереження.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            if (rbText.Checked)
            {
                dialog.Filter = "Текстовий файл (*.txt)|*.txt|Усі файли (*.*)|*.*";
                dialog.DefaultExt = "txt";
                dialog.FileName = "table_data.txt";
            }
            else
            {
                dialog.Filter = "Бінарний файл (*.bin)|*.bin|Усі файли (*.*)|*.*";
                dialog.DefaultExt = "bin";
                dialog.FileName = "table_data.bin";
            }

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SaveTable(dialog.FileName);
                    MessageBox.Show($"Таблицю збережено у файл:\n{Path.GetFileName(dialog.FileName)}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка збереження: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            if (rbText.Checked)
            {
                dialog.Filter = "Текстовий файл (*.txt)|*.txt|Усі файли (*.*)|*.*";
            }
            else
            {
                dialog.Filter = "Бінарний файл (*.bin)|*.bin|Усі файли (*.*)|*.*";
            }

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadTable(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка завантаження: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAddCol_Click(object? sender, EventArgs e)
        {
            string title = txtNewColName.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                title = $"Стовпець {dataGridView.Columns.Count + 1}";
            }

            dataGridView.Columns.Add($"Col{Guid.NewGuid():N}", title);
            txtNewColName.Clear();
        }

        private void BtnRemoveCol_Click(object? sender, EventArgs e)
        {
            string colName = txtNewColName.Text.Trim();
            if (string.IsNullOrEmpty(colName))
            {
                MessageBox.Show("Введіть назву стовпця для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewColumn? target = null;
            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                if (string.Equals(col.HeaderText.Trim(), colName, StringComparison.OrdinalIgnoreCase))
                {
                    target = col;
                    break;
                }
            }

            if (target == null)
            {
                MessageBox.Show($"Стовпець з назвою '{colName}' не знайдено.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView.Columns.Remove(target);
            txtNewColName.Clear();
        }

        private void BtnAddRow_Click(object? sender, EventArgs e)
        {
            if (dataGridView.Columns.Count == 0)
            {
                MessageBox.Show("Спочатку додайте хоча б один стовпець.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dataGridView.Rows.Add();
            dataGridView.CurrentCell = dataGridView.Rows[rowIndex].Cells[0];
        }

        private void BtnRemoveRow_Click(object? sender, EventArgs e)
        {
            string id = txtRowId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Введіть ID рядка для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView.Columns.Count == 0)
            {
                MessageBox.Show("Таблиця порожня.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idColIndex = 0;
            for (int c = 0; c < dataGridView.Columns.Count; c++)
            {
                if (string.Equals(dataGridView.Columns[c].HeaderText.Trim(), "ID", StringComparison.OrdinalIgnoreCase))
                {
                    idColIndex = c;
                    break;
                }
            }

            DataGridViewRow? targetRow = null;
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string cellVal = row.Cells[idColIndex].Value?.ToString()?.Trim() ?? string.Empty;
                if (string.Equals(cellVal, id, StringComparison.OrdinalIgnoreCase))
                {
                    targetRow = row;
                    break;
                }
            }

            if (targetRow == null)
            {
                MessageBox.Show($"Рядок з ID '{id}' не знайдено.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView.Rows.Remove(targetRow);
            txtRowId.Clear();
        }

        private void BtnClearTable_Click(object? sender, EventArgs e)
        {
            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();
        }

        private void FillSampleData()
        {
            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();

            dataGridView.Columns.Add("Col0", "ID");
            dataGridView.Columns.Add("Col1", "Назва товару");
            dataGridView.Columns.Add("Col2", "Категорія");
            dataGridView.Columns.Add("Col3", "Ціна (грн)");

            dataGridView.Rows.Add("1", "Ноутбук", "Електроніка", "32500");
            dataGridView.Rows.Add("2", "Клавіатура", "Периферія", "1850");
            dataGridView.Rows.Add("3", "Монітор 27\"", "Електроніка", "11200");
            dataGridView.Rows.Add("4", "Навушники", "Аудіо", "2400");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(985, 410);
            this.Name = "MainForm";
            this.Text = "Table Adapter";
            this.ResumeLayout(false);
        }
    }
}

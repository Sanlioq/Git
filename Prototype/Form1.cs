using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Prototype
{
    public partial class MainForm : Form
    {
        private ComboBox comboBuilderType = null!;
        private ListBox listMaps = null!;
        private ListBox listLog = null!;
        private TextBox textResult = null!;
        private NumericUpDown numCloneCount = null!;
        private TextBox txtEditName = null!;
        private TextBox txtEditTerrain = null!;
        private TextBox txtEditSpawn = null!;
        private TextBox txtAddEnemy = null!;
        private Label lblCountInfo = null!;

        private MapBuilder _currentBuilder = null!;
        private GameMapDirector _director = null!;

        private readonly List<GameMap> _maps = new List<GameMap>();
        private readonly Dictionary<GameMap, int> _cloneCounters = new Dictionary<GameMap, int>();
        private int _createdCounter = 0;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomUI();

            SetBuilder(new EasyMapBuilder());
        }

        private void InitializeCustomUI()
        {
            this.Text = "Патерни Будівельник та Прототип: Карта гри";
            this.Size = new Size(1105, 610);
            this.MinimumSize = new Size(1105, 610);
            this.StartPosition = FormStartPosition.CenterScreen;

            Font boldFont = new Font("Arial", 9.5f, FontStyle.Bold);

            Label lblSelect = new Label() { Text = "1. Будівельник:", Location = new Point(15, 15), AutoSize = true, Font = boldFont };

            comboBuilderType = new ComboBox() { Location = new Point(140, 12), Width = 205, DropDownStyle = ComboBoxStyle.DropDownList };
            comboBuilderType.Items.Add("Легка карта");
            comboBuilderType.Items.Add("Складна карта");
            comboBuilderType.SelectedIndex = 0;
            comboBuilderType.SelectedIndexChanged += ComboBuilderType_SelectedIndexChanged;

            GroupBox grpManual = new GroupBox() { Text = "2. Покрокове створення (Ручне)", Location = new Point(15, 48), Size = new Size(330, 250) };

            Button btnReset = new Button() { Text = "Reset() - Скинути", Location = new Point(15, 25), Width = 300, Height = 30 };
            btnReset.Click += (s, e) => _currentBuilder.Reset();

            Button btnTerrain = new Button() { Text = "BuildTerrain() - Рельєф", Location = new Point(15, 60), Width = 300, Height = 30 };
            btnTerrain.Click += (s, e) => _currentBuilder.BuildTerrain();

            Button btnEnemies = new Button() { Text = "BuildEnemies() - Вороги", Location = new Point(15, 95), Width = 300, Height = 30 };
            btnEnemies.Click += (s, e) => _currentBuilder.BuildEnemies();

            Button btnItems = new Button() { Text = "BuildItems() - Предмети", Location = new Point(15, 130), Width = 300, Height = 30 };
            btnItems.Click += (s, e) => _currentBuilder.BuildItems();

            Button btnObstacles = new Button() { Text = "BuildObstacles() - Перешкоди", Location = new Point(15, 165), Width = 300, Height = 30 };
            btnObstacles.Click += (s, e) => _currentBuilder.BuildObstacles();

            Button btnSpawn = new Button() { Text = "BuildSpawn() - Точка спавну", Location = new Point(15, 200), Width = 300, Height = 30 };
            btnSpawn.Click += (s, e) => _currentBuilder.BuildSpawn();

            grpManual.Controls.AddRange(new Control[] { btnReset, btnTerrain, btnEnemies, btnItems, btnObstacles, btnSpawn });

            GroupBox grpDirector = new GroupBox() { Text = "2. Створення через Директора", Location = new Point(15, 310), Size = new Size(330, 145) };

            Button btnCreateMap = new Button() { Text = "Director.CreateMap() - Повна карта", Location = new Point(15, 25), Width = 300, Height = 32 };
            btnCreateMap.Click += (s, e) => AddCreatedMap(_director.CreateMap(), "Повна карта");

            Button btnCreateEasy = new Button() { Text = "Director.CreateEasyMap() - Легкий варіант", Location = new Point(15, 63), Width = 300, Height = 32 };
            btnCreateEasy.Click += (s, e) => AddCreatedMap(_director.CreateEasyMap(), "Легкий варіант");

            Button btnCreateHard = new Button() { Text = "Director.CreateHardMap() - Складний варіант", Location = new Point(15, 101), Width = 300, Height = 32 };
            btnCreateHard.Click += (s, e) => AddCreatedMap(_director.CreateHardMap(), "Складний варіант");

            grpDirector.Controls.AddRange(new Control[] { btnCreateMap, btnCreateEasy, btnCreateHard });

            Button btnGetMap = new Button() { Text = "GetMap() - Додати карту до списку", Location = new Point(15, 468), Width = 330, Height = 42, Font = boldFont };
            btnGetMap.Click += (s, e) =>
            {
                GameMap map = _currentBuilder.GetMap();
                if (_maps.Contains(map))
                {
                    map = (GameMap)map.Clone();
                }
                AddCreatedMap(map, "Ручна збірка");
            };

            lblCountInfo = new Label() { Text = "Усього карт у колекції: 0", Location = new Point(15, 522), AutoSize = true, Font = boldFont };

            Label lblMaps = new Label() { Text = "3. Створені карти та копії (Прототип):", Location = new Point(360, 15), AutoSize = true, Font = boldFont };
            listMaps = new ListBox() { Location = new Point(360, 38), Size = new Size(340, 195), Font = new Font("Consolas", 9.5f) };
            listMaps.SelectedIndexChanged += ListMaps_SelectedIndexChanged;

            GroupBox grpClone = new GroupBox() { Text = "Клонування обраної карти", Location = new Point(360, 243), Size = new Size(340, 116) };

            Label lblCloneCount = new Label() { Text = "Кількість копій:", Location = new Point(15, 28), AutoSize = true };
            numCloneCount = new NumericUpDown() { Location = new Point(135, 25), Width = 70, Minimum = 1, Maximum = 100, Value = 1 };

            Button btnClone = new Button() { Text = "Clone() - Створити копії", Location = new Point(15, 62), Width = 205, Height = 38, Font = boldFont };
            btnClone.Click += BtnClone_Click;

            Button btnDelete = new Button() { Text = "Видалити", Location = new Point(228, 62), Width = 97, Height = 38 };
            btnDelete.Click += BtnDelete_Click;

            grpClone.Controls.AddRange(new Control[] { lblCloneCount, numCloneCount, btnClone, btnDelete });

            GroupBox grpEdit = new GroupBox() { Text = "Змінити обрану карту (перевірка копії)", Location = new Point(360, 369), Size = new Size(340, 187) };

            Label lblEditName = new Label() { Text = "Назва:", Location = new Point(15, 28), AutoSize = true };
            txtEditName = new TextBox() { Location = new Point(110, 25), Width = 215 };

            Label lblEditTerrain = new Label() { Text = "Рельєф:", Location = new Point(15, 58), AutoSize = true };
            txtEditTerrain = new TextBox() { Location = new Point(110, 55), Width = 215 };

            Label lblEditSpawn = new Label() { Text = "Спавн:", Location = new Point(15, 88), AutoSize = true };
            txtEditSpawn = new TextBox() { Location = new Point(110, 85), Width = 215 };

            Label lblAddEnemy = new Label() { Text = "+ Ворог:", Location = new Point(15, 118), AutoSize = true };
            txtAddEnemy = new TextBox() { Location = new Point(110, 115), Width = 215 };

            Button btnApplyEdit = new Button() { Text = "Застосувати зміни лише до обраної", Location = new Point(15, 146), Width = 310, Height = 30 };
            btnApplyEdit.Click += BtnApplyEdit_Click;

            grpEdit.Controls.AddRange(new Control[] { lblEditName, txtEditName, lblEditTerrain, txtEditTerrain, lblEditSpawn, txtEditSpawn, lblAddEnemy, txtAddEnemy, btnApplyEdit });

            Label lblResult = new Label() { Text = "Деталі обраної карти:", Location = new Point(715, 15), AutoSize = true, Font = boldFont };
            textResult = new TextBox() { Location = new Point(715, 38), Size = new Size(355, 220), Multiline = true, ReadOnly = true, Font = new Font("Consolas", 9.5f), ScrollBars = ScrollBars.Vertical };

            Label lblLog = new Label() { Text = "Журнал виконання (Лог):", Location = new Point(715, 270), AutoSize = true, Font = boldFont };
            listLog = new ListBox() { Location = new Point(715, 293), Size = new Size(355, 263), Font = new Font("Consolas", 9.5f) };

            this.Controls.AddRange(new Control[]
            {
                lblSelect, comboBuilderType, grpManual, grpDirector, btnGetMap, lblCountInfo,
                lblMaps, listMaps, grpClone, grpEdit,
                lblResult, textResult, lblLog, listLog
            });
        }

        private void ComboBuilderType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (comboBuilderType.SelectedIndex == 0)
            {
                SetBuilder(new EasyMapBuilder());
            }
            else
            {
                SetBuilder(new HardMapBuilder());
            }
        }

        private void SetBuilder(MapBuilder builder)
        {
            if (_currentBuilder != null)
            {
                _currentBuilder.OnStepCompleted -= Builder_OnStepCompleted;
            }

            _currentBuilder = builder;
            _currentBuilder.OnStepCompleted += Builder_OnStepCompleted;

            if (_director == null)
            {
                _director = new GameMapDirector(_currentBuilder);
            }
            else
            {
                _director.SetBuilder(_currentBuilder);
            }

            LogMessage($"--- Змінено на {_currentBuilder.GetType().Name} ---");
        }

        private void AddCreatedMap(GameMap map, string label)
        {
            _createdCounter++;
            map.SetName($"Карта #{_createdCounter} ({label})");
            _maps.Add(map);
            listMaps.Items.Add(map.GetListTitle());
            listMaps.SelectedIndex = _maps.Count - 1;
            UpdateCountInfo();
            LogMessage($"--- Карту '{map.GetName()}' додано до списку ---");
        }

        private void BtnClone_Click(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;
            if (index < 0 || index >= _maps.Count)
            {
                MessageBox.Show("Спочатку створіть і виберіть карту у списку.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GameMap selectedMap = _maps[index];
            int count = (int)numCloneCount.Value;

            if (!_cloneCounters.ContainsKey(selectedMap))
            {
                _cloneCounters[selectedMap] = 0;
            }

            for (int i = 0; i < count; i++)
            {
                _cloneCounters[selectedMap]++;
                GameMap copy = (GameMap)selectedMap.Clone();
                copy.SetName($"{selectedMap.GetName()} — Копія {_cloneCounters[selectedMap]}");
                _maps.Add(copy);
                listMaps.Items.Add(copy.GetListTitle());
            }

            listMaps.SelectedIndex = _maps.Count - 1;
            UpdateCountInfo();
            LogMessage($"Prototype.Clone(): створено копій ({count}) для '{selectedMap.GetName()}'.");
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;
            if (index < 0 || index >= _maps.Count)
            {
                return;
            }

            GameMap removed = _maps[index];
            _maps.RemoveAt(index);
            _cloneCounters.Remove(removed);
            listMaps.Items.RemoveAt(index);

            if (_maps.Count > 0)
            {
                listMaps.SelectedIndex = Math.Min(index, _maps.Count - 1);
            }
            else
            {
                textResult.Clear();
                txtEditName.Clear();
                txtEditTerrain.Clear();
                txtEditSpawn.Clear();
                txtAddEnemy.Clear();
            }

            UpdateCountInfo();
            LogMessage($"Видалено карту '{removed.GetName()}'.");
        }

        private void BtnApplyEdit_Click(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;
            if (index < 0 || index >= _maps.Count)
            {
                MessageBox.Show("Виберіть карту для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GameMap selectedMap = _maps[index];

            if (!string.IsNullOrWhiteSpace(txtEditName.Text))
            {
                selectedMap.SetName(txtEditName.Text.Trim());
            }
            selectedMap.SetTerrain(txtEditTerrain.Text.Trim());
            selectedMap.SetSpawnPoint(txtEditSpawn.Text.Trim());

            if (!string.IsNullOrWhiteSpace(txtAddEnemy.Text))
            {
                selectedMap.AddEnemy(txtAddEnemy.Text.Trim());
                txtAddEnemy.Clear();
            }

            listMaps.Items[index] = selectedMap.GetListTitle();
            ShowSelectedMap(selectedMap);
            LogMessage($"Оновлено лише '{selectedMap.GetName()}' (інші копії не змінені).");
        }

        private void ListMaps_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;
            if (index < 0 || index >= _maps.Count)
            {
                return;
            }

            ShowSelectedMap(_maps[index]);
        }

        private void ShowSelectedMap(GameMap map)
        {
            textResult.Text = map.ToString();
            txtEditName.Text = map.GetName();
            txtEditTerrain.Text = map.GetTerrain();
            txtEditSpawn.Text = map.GetSpawnPoint();
        }

        private void UpdateCountInfo()
        {
            lblCountInfo.Text = $"Усього карт у колекції: {_maps.Count}";
        }

        private void Builder_OnStepCompleted(string message)
        {
            LogMessage(message);
        }

        private void LogMessage(string message)
        {
            if (listLog.InvokeRequired)
            {
                listLog.Invoke(new Action(() => LogMessage(message)));
                return;
            }
            listLog.Items.Add(message);
            listLog.TopIndex = listLog.Items.Count - 1;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1085, 570);
            this.Name = "MainForm";
            this.Text = "Game Map Builder";
            this.ResumeLayout(false);
        }
    }
}

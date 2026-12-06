using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutobahnFlyweight
{
    public class RoadPanel : Panel
    {
        public RoadPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    public partial class MainForm : Form
    {
        private readonly List<FlyCar> flyCars = new List<FlyCar>();
        private readonly List<HeavyCar> heavyCars = new List<HeavyCar>();
        private readonly CarTypeFactory factory = new CarTypeFactory();
        private readonly Random random = new Random();
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        private RoadPanel roadPanel = null!;
        private CheckBox chkSedan = null!;
        private CheckBox chkTruck = null!;
        private CheckBox chkBus = null!;
        private CheckBox chkSport = null!;
        private Button btnPause = null!;
        private Label lblStatus = null!;

        private const int LaneCount = 4;
        private const int GrassHeight = 45;
        private const int LaneHeight = 72;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomUI();

            timer.Interval = 25;
            timer.Tick += (s, e) => OnTimerTick();
            timer.Start();

            SpawnFlyCars(12);
        }

        private void InitializeCustomUI()
        {
            Text = "Патерн Легковаговик: Імітація руху автобаном";
            Size = new Size(1140, 565);
            MinimumSize = new Size(1140, 565);
            StartPosition = FormStartPosition.CenterScreen;

            Font boldFont = new Font("Arial", 9f, FontStyle.Bold);

            Panel topPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(245, 246, 248)
            };

            GroupBox grpTypes = new GroupBox()
            {
                Text = "Набір різновидів машин",
                Location = new Point(12, 8),
                Size = new Size(300, 82)
            };

            chkSedan = new CheckBox() { Text = "Седан", Location = new Point(14, 24), AutoSize = true, Checked = true };
            chkTruck = new CheckBox() { Text = "Вантажівка", Location = new Point(140, 24), AutoSize = true, Checked = true };
            chkBus = new CheckBox() { Text = "Автобус", Location = new Point(14, 52), AutoSize = true, Checked = true };
            chkSport = new CheckBox() { Text = "Спорткар", Location = new Point(140, 52), AutoSize = true, Checked = true };

            grpTypes.Controls.AddRange(new Control[] { chkSedan, chkTruck, chkBus, chkSport });

            GroupBox grpActions = new GroupBox()
            {
                Text = "Керування автобаном",
                Location = new Point(322, 8),
                Size = new Size(790, 82)
            };

            Button btnAdd10Fly = new Button() { Text = "+10 (патерн Легковаговик)", Location = new Point(10, 26), Width = 188, Height = 40, Font = boldFont };
            btnAdd10Fly.Click += (s, e) => SpawnFlyCars(10);

            Button btnAdd100Fly = new Button() { Text = "+100 (патерн Легковаговик)", Location = new Point(204, 26), Width = 195, Height = 40, Font = boldFont };
            btnAdd100Fly.Click += (s, e) => SpawnFlyCars(100);

            Button btnAdd10Heavy = new Button() { Text = "+10 (без патерну Легковаговик)", Location = new Point(405, 26), Width = 205, Height = 40 };
            btnAdd10Heavy.Click += (s, e) => SpawnHeavyCars(10);

            btnPause = new Button() { Text = "Пауза", Location = new Point(616, 26), Width = 78, Height = 40 };
            btnPause.Click += BtnPause_Click;

            Button btnClear = new Button() { Text = "Очистити", Location = new Point(700, 26), Width = 80, Height = 40 };
            btnClear.Click += BtnClear_Click;

            grpActions.Controls.AddRange(new Control[] { btnAdd10Fly, btnAdd100Fly, btnAdd10Heavy, btnPause, btnClear });
            topPanel.Controls.AddRange(new Control[] { grpTypes, grpActions });

            Panel statusPanel = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(235, 238, 242)
            };

            lblStatus = new Label()
            {
                Location = new Point(14, 9),
                AutoSize = true,
                Font = boldFont
            };
            statusPanel.Controls.Add(lblStatus);

            roadPanel = new RoadPanel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(72, 138, 66)
            };
            roadPanel.Paint += RoadPanel_Paint;

            Controls.Add(roadPanel);
            Controls.Add(topPanel);
            Controls.Add(statusPanel);
        }

        private List<string> GetSelectedTypes()
        {
            List<string> selected = new List<string>();
            if (chkSedan.Checked) selected.Add("Sedan");
            if (chkTruck.Checked) selected.Add("Truck");
            if (chkBus.Checked) selected.Add("Bus");
            if (chkSport.Checked) selected.Add("Sport");
            return selected;
        }

        private float GetLaneSpeed(int lane, string key)
        {
            float baseSpeed = lane switch
            {
                0 => 7.5f,
                1 => 5.8f,
                2 => 4.2f,
                _ => 3.0f
            };
            if (key == "Sport") baseSpeed += 2.2f;
            if (key == "Truck") baseSpeed = Math.Max(2.2f, baseSpeed - 1.2f);
            return baseSpeed + (float)(random.NextDouble() * 1.4 - 0.5);
        }

        private float GetLaneY(int lane, int carHeight)
        {
            return GrassHeight + lane * LaneHeight + (LaneHeight - carHeight) / 2f;
        }

        public void SpawnFlyCars(int count)
        {
            List<string> keys = GetSelectedTypes();
            if (keys.Count == 0)
            {
                MessageBox.Show("Оберіть хоча б один різновид машин.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int width = Math.Max(900, roadPanel.Width);
            for (int i = 0; i < count; i++)
            {
                string key = keys[random.Next(keys.Count)];
                CarType type = factory.GetCarType(key);
                int lane = random.Next(LaneCount);
                float x = random.Next(0, width);
                float y = GetLaneY(lane, type.Height);
                float speed = GetLaneSpeed(lane, key);

                flyCars.Add(new FlyCar(x, y, lane, speed, type));
            }

            UpdateStatus();
            roadPanel.Invalidate();
        }

        public void SpawnHeavyCars(int count)
        {
            List<string> keys = GetSelectedTypes();
            if (keys.Count == 0)
            {
                MessageBox.Show("Оберіть хоча б один різновид машин.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int width = Math.Max(900, roadPanel.Width);
            for (int i = 0; i < count; i++)
            {
                string key = keys[random.Next(keys.Count)];
                int lane = random.Next(LaneCount);
                int estH = key == "Truck" ? 44 : key == "Bus" ? 42 : 36;
                float x = random.Next(0, width);
                float y = GetLaneY(lane, estH);
                float speed = GetLaneSpeed(lane, key);

                heavyCars.Add(new HeavyCar(x, y, lane, speed, key));
            }

            UpdateStatus();
            roadPanel.Invalidate();
        }

        public void OnTimerTick()
        {
            int width = roadPanel.Width;
            foreach (FlyCar car in flyCars)
            {
                car.Move(width);
            }
            foreach (HeavyCar car in heavyCars)
            {
                car.Move(width);
            }

            roadPanel.Invalidate();
            UpdateStatus();
        }

        private void RoadPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = roadPanel.Width;
            int roadTop = GrassHeight;
            int roadHeight = LaneCount * LaneHeight;

            using SolidBrush asphalt = new SolidBrush(Color.FromArgb(52, 56, 62));
            g.FillRectangle(asphalt, 0, roadTop, w, roadHeight);

            using Pen borderPen = new Pen(Color.White, 4);
            g.DrawLine(borderPen, 0, roadTop + 2, w, roadTop + 2);
            g.DrawLine(borderPen, 0, roadTop + roadHeight - 2, w, roadTop + roadHeight - 2);

            using Pen dashPen = new Pen(Color.FromArgb(230, 230, 230), 2);
            dashPen.DashPattern = new float[] { 16, 14 };
            for (int lane = 1; lane < LaneCount; lane++)
            {
                int y = roadTop + lane * LaneHeight;
                g.DrawLine(dashPen, 0, y, w, y);
            }

            foreach (FlyCar car in flyCars)
            {
                car.Show(g);
            }
            foreach (HeavyCar car in heavyCars)
            {
                car.Show(g);
            }
        }

        private void BtnPause_Click(object? sender, EventArgs e)
        {
            if (timer.Enabled)
            {
                timer.Stop();
                btnPause.Text = "Старт";
            }
            else
            {
                timer.Start();
                btnPause.Text = "Пауза";
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            flyCars.Clear();
            foreach (HeavyCar car in heavyCars)
            {
                car.Dispose();
            }
            heavyCars.Clear();
            factory.Clear();
            GC.Collect();
            UpdateStatus();
            roadPanel.Invalidate();
        }

        private void UpdateStatus()
        {
            double ramMb = Process.GetCurrentProcess().PrivateMemorySize64 / (1024.0 * 1024.0);
            int totalSprites = factory.GetCachedCount() + heavyCars.Count;
            lblStatus.Text =
                $"Машин (патерн Легковаговик): {flyCars.Count}   |   Без патерну Легковаговик: {heavyCars.Count}   |   " +
                $"Спрайтів у кеші: {factory.GetCachedCount()} (усього Bitmap: {totalSprites})   |   Пам'ять: {ramMb:F1} МБ";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            foreach (HeavyCar car in heavyCars)
            {
                car.Dispose();
            }
            factory.Clear();
            base.OnFormClosed(e);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            ClientSize = new Size(1045, 525);
            Name = "MainForm";
            Text = "Autobahn Flyweight";
            ResumeLayout(false);
        }
    }
}

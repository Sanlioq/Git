using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarDecoratorApp
{
    public class CarPreviewPanel : Panel
    {
        public CarPreviewPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    public partial class MainForm : Form
    {
        private ICar currentCar = null!;

        private RadioButton rbSedan = null!;
        private RadioButton rbSuv = null!;
        private RadioButton rbTruck = null!;
        private CarPreviewPanel previewPanel = null!;
        private TextBox txtInfo = null!;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomUI();

            SelectBaseCar(new Sedan());
        }

        public void SelectBaseCar(ICar car)
        {
            currentCar = car;
            ShowCarInfo();
        }

        public void ApplyDecorator(CarDecorator d)
        {
            currentCar = d;
            ShowCarInfo();
        }

        public void ShowCarInfo()
        {
            txtInfo.Text =
                $"Комплектація:\r\n{currentCar.GetDescription()}\r\n\r\n" +
                $"Підсумкова вартість: ${currentCar.GetPrice():N0}\r\n" +
                $"Максимальна швидкість: {currentCar.GetMaxSpeed()} км/год";

            previewPanel.Invalidate();
        }

        private void InitializeCustomUI()
        {
            Text = "Патерн Декоратор: Конфігуратор різних видів машин";
            Size = new Size(940, 520);
            MinimumSize = new Size(940, 520);
            StartPosition = FormStartPosition.CenterScreen;

            Font boldFont = new Font("Arial", 9.5f, FontStyle.Bold);

            GroupBox grpBase = new GroupBox()
            {
                Text = "1. Виберіть базовий вид машини",
                Location = new Point(15, 15),
                Size = new Size(340, 125)
            };

            rbSedan = new RadioButton() { Text = "Седан ($22 000, 190 км/год)", Location = new Point(16, 28), AutoSize = true, Checked = true };
            rbSedan.CheckedChanged += BaseCar_CheckedChanged;

            rbSuv = new RadioButton() { Text = "Позашляховик SUV ($34 000, 180 км/год)", Location = new Point(16, 58), AutoSize = true };
            rbSuv.CheckedChanged += BaseCar_CheckedChanged;

            rbTruck = new RadioButton() { Text = "Вантажівка ($48 000, 130 км/год)", Location = new Point(16, 88), AutoSize = true };
            rbTruck.CheckedChanged += BaseCar_CheckedChanged;

            grpBase.Controls.AddRange(new Control[] { rbSedan, rbSuv, rbTruck });

            GroupBox grpDecorators = new GroupBox()
            {
                Text = "2. Додати декоратори обладнання",
                Location = new Point(15, 152),
                Size = new Size(340, 310)
            };

            Button btnTurbo = new Button() { Text = "+ Турбодвигун (+$4 500, +35 км/год)", Location = new Point(15, 28), Width = 310, Height = 38 };
            btnTurbo.Click += (s, e) => ApplyDecorator(new TurboEngineDecorator(currentCar));

            Button btnArmor = new Button() { Text = "+ Броньований пакет (+$8 000, -15 км/год)", Location = new Point(15, 74), Width = 310, Height = 38 };
            btnArmor.Click += (s, e) => ApplyDecorator(new ArmorPackageDecorator(currentCar));

            Button btnAutopilot = new Button() { Text = "+ Автопілот та GPS (+$3 200)", Location = new Point(15, 120), Width = 310, Height = 38 };
            btnAutopilot.Click += (s, e) => ApplyDecorator(new AutopilotDecorator(currentCar));

            Button btnSpoiler = new Button() { Text = "+ Спортивний спойлер (+$1 500, +12 км/год)", Location = new Point(15, 166), Width = 310, Height = 38 };
            btnSpoiler.Click += (s, e) => ApplyDecorator(new SportSpoilerDecorator(currentCar));

            Button btnUnwrap = new Button() { Text = "Зняти останній декоратор", Location = new Point(15, 218), Width = 310, Height = 34 };
            btnUnwrap.Click += BtnUnwrap_Click;

            Button btnReset = new Button() { Text = "Скинути всі декоратори", Location = new Point(15, 258), Width = 310, Height = 34 };
            btnReset.Click += (s, e) => ResetToSelectedBaseCar();

            grpDecorators.Controls.AddRange(new Control[] { btnTurbo, btnArmor, btnAutopilot, btnSpoiler, btnUnwrap, btnReset });

            GroupBox grpPreview = new GroupBox()
            {
                Text = "Візуалізація машини",
                Location = new Point(370, 15),
                Size = new Size(535, 235)
            };

            previewPanel = new CarPreviewPanel()
            {
                Location = new Point(12, 24),
                Size = new Size(511, 198),
                BackColor = Color.FromArgb(242, 246, 250)
            };
            previewPanel.Paint += PreviewPanel_Paint;
            grpPreview.Controls.Add(previewPanel);

            GroupBox grpInfo = new GroupBox()
            {
                Text = "Характеристики поточного об'єкта (ICar)",
                Location = new Point(370, 262),
                Size = new Size(535, 200)
            };

            txtInfo = new TextBox()
            {
                Location = new Point(12, 24),
                Size = new Size(511, 162),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10f),
                BackColor = Color.White
            };
            grpInfo.Controls.Add(txtInfo);

            Controls.AddRange(new Control[] { grpBase, grpDecorators, grpPreview, grpInfo });
        }

        private void BaseCar_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked)
            {
                return;
            }
            ResetToSelectedBaseCar();
        }

        private void ResetToSelectedBaseCar()
        {
            if (rbSuv.Checked)
            {
                SelectBaseCar(new SUV());
            }
            else if (rbTruck.Checked)
            {
                SelectBaseCar(new Truck());
            }
            else
            {
                SelectBaseCar(new Sedan());
            }
        }

        private void BtnUnwrap_Click(object? sender, EventArgs e)
        {
            if (currentCar is CarDecorator dec)
            {
                currentCar = dec.GetWrappedCar();
                ShowCarInfo();
            }
        }

        private static void CollectChain(ICar car, out string baseType, out HashSet<string> decorators)
        {
            decorators = new HashSet<string>();
            ICar node = car;
            while (node is CarDecorator dec)
            {
                decorators.Add(dec.GetType().Name);
                node = dec.GetWrappedCar();
            }
            baseType = node.GetType().Name;
        }

        private void PreviewPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (currentCar == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = previewPanel.Width;
            int h = previewPanel.Height;
            int roadY = h - 38;

            using (SolidBrush road = new SolidBrush(Color.FromArgb(65, 70, 78)))
            {
                g.FillRectangle(road, 0, roadY, w, 38);
            }
            using (Pen dash = new Pen(Color.White, 2) { DashPattern = new float[] { 12, 10 } })
            {
                g.DrawLine(dash, 0, roadY + 19, w, roadY + 19);
            }

            CollectChain(currentCar, out string baseType, out HashSet<string> decorators);

            bool hasTurbo = decorators.Contains(nameof(TurboEngineDecorator));
            bool hasArmor = decorators.Contains(nameof(ArmorPackageDecorator));
            bool hasAutopilot = decorators.Contains(nameof(AutopilotDecorator));
            bool hasSpoiler = decorators.Contains(nameof(SportSpoilerDecorator));

            if (hasTurbo)
            {
                PointF[] flameOuter = { new PointF(95, roadY - 28), new PointF(42, roadY - 40), new PointF(58, roadY - 26), new PointF(35, roadY - 16), new PointF(95, roadY - 18) };
                using SolidBrush flameBrush = new SolidBrush(Color.FromArgb(255, 110, 20));
                g.FillPolygon(flameBrush, flameOuter);
            }

            int roofTopY;
            int rearX = 100;
            int frontX = 395;

            if (baseType == nameof(Sedan))
            {
                roofTopY = roadY - 82;
                using SolidBrush body = new SolidBrush(hasArmor ? Color.FromArgb(90, 102, 112) : Color.FromArgb(41, 128, 185));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(195, 228, 248));
                using Pen border = new Pen(Color.FromArgb(25, 55, 85), hasArmor ? 3.5f : 2f);

                g.FillRectangle(body, rearX, roadY - 50, 295, 34);
                g.DrawRectangle(border, rearX, roadY - 50, 295, 34);

                Point[] cabin = { new Point(155, roadY - 50), new Point(195, roofTopY), new Point(310, roofTopY), new Point(350, roadY - 50) };
                g.FillPolygon(body, cabin);
                g.DrawPolygon(border, cabin);

                Point[] win = { new Point(168, roadY - 50), new Point(201, roofTopY + 6), new Point(304, roofTopY + 6), new Point(338, roadY - 50) };
                g.FillPolygon(glass, win);
            }
            else if (baseType == nameof(SUV))
            {
                roofTopY = roadY - 98;
                using SolidBrush body = new SolidBrush(hasArmor ? Color.FromArgb(85, 98, 92) : Color.FromArgb(39, 145, 96));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(195, 228, 248));
                using Pen border = new Pen(Color.FromArgb(22, 75, 50), hasArmor ? 3.5f : 2f);

                g.FillRectangle(body, rearX, roadY - 58, 300, 42);
                g.DrawRectangle(border, rearX, roadY - 58, 300, 42);

                Point[] cabin = { new Point(115, roadY - 58), new Point(135, roofTopY), new Point(315, roofTopY), new Point(350, roadY - 58) };
                g.FillPolygon(body, cabin);
                g.DrawPolygon(border, cabin);

                Point[] win = { new Point(128, roadY - 58), new Point(144, roofTopY + 7), new Point(308, roofTopY + 7), new Point(338, roadY - 58) };
                g.FillPolygon(glass, win);
            }
            else
            {
                roofTopY = roadY - 112;
                frontX = 415;
                using SolidBrush cargo = new SolidBrush(hasArmor ? Color.FromArgb(100, 105, 112) : Color.FromArgb(220, 120, 35));
                using SolidBrush cab = new SolidBrush(hasArmor ? Color.FromArgb(80, 86, 94) : Color.FromArgb(195, 85, 15));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(195, 228, 248));
                using Pen border = new Pen(Color.FromArgb(95, 45, 10), hasArmor ? 3.5f : 2f);

                g.FillRectangle(cargo, 95, roadY - 112, 215, 94);
                g.DrawRectangle(border, 95, roadY - 112, 215, 94);

                g.FillRectangle(cab, 316, roadY - 88, 98, 70);
                g.DrawRectangle(border, 316, roadY - 88, 98, 70);
                g.FillRectangle(glass, 362, roadY - 80, 44, 34);
            }

            if (hasArmor)
            {
                using Pen armorBar = new Pen(Color.FromArgb(45, 50, 55), 5);
                g.DrawLine(armorBar, frontX + 6, roadY - 52, frontX + 14, roadY - 18);
                g.DrawLine(armorBar, frontX, roadY - 46, frontX + 12, roadY - 46);
                g.DrawLine(armorBar, frontX, roadY - 24, frontX + 14, roadY - 24);
            }

            if (hasSpoiler)
            {
                using Pen spoilerPen = new Pen(Color.FromArgb(200, 35, 35), 4);
                int spY = baseType == nameof(Truck) ? roadY - 112 : roadY - 54;
                g.DrawLine(spoilerPen, rearX + 8, spY, rearX - 8, spY - 18);
                g.DrawLine(spoilerPen, rearX - 18, spY - 18, rearX + 14, spY - 18);
            }

            if (hasAutopilot)
            {
                int domeX = baseType == nameof(Truck) ? 350 : 250;
                int domeY = baseType == nameof(Truck) ? roadY - 98 : roofTopY - 10;
                using SolidBrush dome = new SolidBrush(Color.FromArgb(52, 73, 94));
                using Pen wave = new Pen(Color.FromArgb(41, 128, 185), 2);
                g.FillEllipse(dome, domeX - 10, domeY, 20, 12);
                g.DrawArc(wave, domeX - 16, domeY - 12, 32, 20, 200, 140);
                g.DrawArc(wave, domeX - 24, domeY - 20, 48, 28, 205, 130);
            }

            if (hasTurbo)
            {
                int scoopX = baseType == nameof(Truck) ? 375 : 352;
                int scoopY = baseType == nameof(Truck) ? roadY - 95 : roadY - 57;
                using SolidBrush scoop = new SolidBrush(Color.FromArgb(35, 35, 35));
                g.FillRectangle(scoop, scoopX, scoopY, 24, 7);
            }

            DrawWheel(g, 150, roadY - 18);
            if (baseType == nameof(Truck))
            {
                DrawWheel(g, 215, roadY - 18);
                DrawWheel(g, 368, roadY - 18);
            }
            else
            {
                DrawWheel(g, 345, roadY - 18);
            }
        }

        private static void DrawWheel(Graphics g, int cx, int cy)
        {
            using SolidBrush tire = new SolidBrush(Color.FromArgb(28, 28, 30));
            using SolidBrush rim = new SolidBrush(Color.FromArgb(190, 198, 205));
            g.FillEllipse(tire, cx - 20, cy - 20, 40, 40);
            g.FillEllipse(rim, cx - 10, cy - 10, 20, 20);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            ClientSize = new Size(925, 480);
            Name = "MainForm";
            Text = "Car Decorator";
            ResumeLayout(false);
        }
    }
}

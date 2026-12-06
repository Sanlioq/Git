using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutobahnFlyweight
{
    public abstract class CarType : IDisposable
    {
        public string ModelName { get; protected set; } = "";
        public int Width { get; protected set; }
        public int Height { get; protected set; }
        public Bitmap Sprite { get; protected set; } = null!;

        public void Draw(Graphics g, float x, float y)
        {
            g.DrawImage(Sprite, x, y, Width, Height);
        }

        protected static Bitmap CreateSprite(Action<Graphics, int, int> drawAction)
        {
            const int w = 900;
            const int h = 450;
            Bitmap bmp = new Bitmap(w, h);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            drawAction(g, w, h);
            return bmp;
        }

        public void Dispose()
        {
            Sprite?.Dispose();
        }
    }

    public class SedanType : CarType
    {
        public SedanType()
        {
            ModelName = "Седан";
            Width = 76;
            Height = 36;
            Sprite = CreateSprite((g, w, h) =>
            {
                using SolidBrush body = new SolidBrush(Color.FromArgb(41, 128, 185));
                using SolidBrush roof = new SolidBrush(Color.FromArgb(52, 152, 219));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(200, 230, 250));
                using SolidBrush wheel = new SolidBrush(Color.FromArgb(30, 30, 30));
                using SolidBrush light = new SolidBrush(Color.Yellow);
                using SolidBrush tail = new SolidBrush(Color.Crimson);
                using Pen outline = new Pen(Color.FromArgb(25, 70, 105), 10);

                g.FillRectangle(wheel, 120, 15, 170, 50);
                g.FillRectangle(wheel, 610, 15, 170, 50);
                g.FillRectangle(wheel, 120, h - 65, 170, 50);
                g.FillRectangle(wheel, 610, h - 65, 170, 50);

                g.FillRectangle(body, 40, 50, w - 80, h - 100);
                g.DrawRectangle(outline, 40, 50, w - 80, h - 100);

                g.FillRectangle(glass, 210, 85, 450, h - 170);
                g.FillRectangle(roof, 290, 95, 250, h - 190);

                g.FillRectangle(light, w - 65, 75, 25, 70);
                g.FillRectangle(light, w - 65, h - 145, 25, 70);
                g.FillRectangle(tail, 40, 75, 22, 70);
                g.FillRectangle(tail, 40, h - 145, 22, 70);
            });
        }
    }

    public class TruckType : CarType
    {
        public TruckType()
        {
            ModelName = "Вантажівка";
            Width = 126;
            Height = 44;
            Sprite = CreateSprite((g, w, h) =>
            {
                using SolidBrush trailer = new SolidBrush(Color.FromArgb(230, 126, 34));
                using SolidBrush cab = new SolidBrush(Color.FromArgb(211, 84, 0));
                using SolidBrush stripe = new SolidBrush(Color.FromArgb(245, 176, 65));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(190, 225, 245));
                using SolidBrush wheel = new SolidBrush(Color.FromArgb(25, 25, 25));
                using SolidBrush light = new SolidBrush(Color.Yellow);
                using Pen outline = new Pen(Color.FromArgb(120, 48, 0), 10);

                g.FillRectangle(wheel, 100, 12, 130, 45);
                g.FillRectangle(wheel, 280, 12, 130, 45);
                g.FillRectangle(wheel, 690, 12, 130, 45);
                g.FillRectangle(wheel, 100, h - 57, 130, 45);
                g.FillRectangle(wheel, 280, h - 57, 130, 45);
                g.FillRectangle(wheel, 690, h - 57, 130, 45);

                g.FillRectangle(trailer, 30, 42, 570, h - 84);
                g.DrawRectangle(outline, 30, 42, 570, h - 84);
                g.FillRectangle(stripe, 60, h / 2 - 25, 510, 50);

                g.FillRectangle(cab, 620, 52, 245, h - 104);
                g.DrawRectangle(outline, 620, 52, 245, h - 104);
                g.FillRectangle(glass, 745, 78, 85, h - 156);

                g.FillRectangle(light, 840, 72, 25, 65);
                g.FillRectangle(light, 840, h - 137, 25, 65);
            });
        }
    }

    public class BusType : CarType
    {
        public BusType()
        {
            ModelName = "Автобус";
            Width = 114;
            Height = 42;
            Sprite = CreateSprite((g, w, h) =>
            {
                using SolidBrush body = new SolidBrush(Color.FromArgb(241, 196, 15));
                using SolidBrush roof = new SolidBrush(Color.FromArgb(247, 220, 111));
                using SolidBrush glass = new SolidBrush(Color.FromArgb(180, 220, 245));
                using SolidBrush wheel = new SolidBrush(Color.FromArgb(30, 30, 30));
                using SolidBrush light = new SolidBrush(Color.White);
                using SolidBrush tail = new SolidBrush(Color.Red);
                using Pen outline = new Pen(Color.FromArgb(154, 125, 10), 10);

                g.FillRectangle(wheel, 140, 12, 150, 45);
                g.FillRectangle(wheel, 640, 12, 150, 45);
                g.FillRectangle(wheel, 140, h - 57, 150, 45);
                g.FillRectangle(wheel, 640, h - 57, 150, 45);

                g.FillRectangle(body, 30, 42, w - 60, h - 84);
                g.DrawRectangle(outline, 30, 42, w - 60, h - 84);

                g.FillRectangle(roof, 100, 90, w - 240, h - 180);
                g.FillRectangle(glass, w - 125, 68, 70, h - 136);
                g.FillRectangle(glass, 55, 68, 45, h - 136);

                g.FillRectangle(light, w - 52, 68, 22, 60);
                g.FillRectangle(light, w - 52, h - 128, 22, 60);
                g.FillRectangle(tail, 30, 68, 20, 60);
                g.FillRectangle(tail, 30, h - 128, 20, 60);
            });
        }
    }

    public class SportCarType : CarType
    {
        public SportCarType()
        {
            ModelName = "Спорткар";
            Width = 74;
            Height = 34;
            Sprite = CreateSprite((g, w, h) =>
            {
                using SolidBrush body = new SolidBrush(Color.FromArgb(231, 76, 60));
                using SolidBrush stripe = new SolidBrush(Color.White);
                using SolidBrush glass = new SolidBrush(Color.FromArgb(44, 62, 80));
                using SolidBrush spoiler = new SolidBrush(Color.FromArgb(30, 30, 30));
                using SolidBrush light = new SolidBrush(Color.LightYellow);
                using Pen outline = new Pen(Color.FromArgb(146, 43, 33), 10);

                g.FillRectangle(spoiler, 115, 18, 175, 48);
                g.FillRectangle(spoiler, 610, 18, 175, 48);
                g.FillRectangle(spoiler, 115, h - 66, 175, 48);
                g.FillRectangle(spoiler, 610, h - 66, 175, 48);

                g.FillRectangle(body, 45, 55, w - 90, h - 110);
                g.DrawRectangle(outline, 45, 55, w - 90, h - 110);

                g.FillRectangle(stripe, 45, h / 2 - 22, w - 90, 44);
                g.FillRectangle(glass, 260, 95, 360, h - 190);
                g.FillRectangle(spoiler, 55, 65, 55, h - 130);

                g.FillRectangle(light, w - 70, 75, 25, 65);
                g.FillRectangle(light, w - 70, h - 140, 25, 65);
            });
        }
    }
}

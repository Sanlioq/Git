using System.Drawing;

namespace AutobahnFlyweight
{
    public class FlyCar
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Lane { get; set; }
        public float Speed { get; set; }
        private readonly CarType carType;

        public FlyCar(float x, float y, int lane, float speed, CarType type)
        {
            X = x;
            Y = y;
            Lane = lane;
            Speed = speed;
            carType = type;
        }

        public void Move(int roadWidth)
        {
            X += Speed;
            if (X > roadWidth + 20)
            {
                X = -carType.Width - 20;
            }
        }

        public void Show(Graphics g)
        {
            carType.Draw(g, X, Y);
        }
    }
}

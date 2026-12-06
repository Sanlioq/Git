using System;
using System.Drawing;

namespace AutobahnFlyweight
{
    public class HeavyCar : IDisposable
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Lane { get; set; }
        public float Speed { get; set; }
        private readonly CarType ownedType;

        public HeavyCar(float x, float y, int lane, float speed, string key)
        {
            X = x;
            Y = y;
            Lane = lane;
            Speed = speed;
            ownedType = key switch
            {
                "Sedan" => new SedanType(),
                "Truck" => new TruckType(),
                "Bus" => new BusType(),
                "Sport" => new SportCarType(),
                _ => new SedanType()
            };
        }

        public void Move(int roadWidth)
        {
            X += Speed;
            if (X > roadWidth + 20)
            {
                X = -ownedType.Width - 20;
            }
        }

        public void Show(Graphics g)
        {
            ownedType.Draw(g, X, Y);
        }

        public void Dispose()
        {
            ownedType.Dispose();
        }
    }
}

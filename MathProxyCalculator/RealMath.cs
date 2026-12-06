using System;

namespace MathProxyCalculator
{
    public class RealMath : IMath
    {
        public double Add(double x, double y) => x + y;
        public double Sub(double x, double y) => x - y;
        public double Mul(double x, double y) => x * y;
        public double Div(double x, double y) => x / y;
        public double Pow(double x, double y) => Math.Pow(x, y);
        public double Sqrt(double x) => Math.Sqrt(x);
        public double Log(double x) => Math.Log10(x);
    }
}

namespace MathProxyCalculator
{
    public interface IMath
    {
        double Add(double x, double y);
        double Sub(double x, double y);
        double Mul(double x, double y);
        double Div(double x, double y);
        double Pow(double x, double y);
        double Sqrt(double x);
        double Log(double x);
    }
}

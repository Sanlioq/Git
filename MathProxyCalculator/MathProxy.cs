using System;
using System.Globalization;

namespace MathProxyCalculator
{
    public class MathProxy : IMath
    {
        private const double MaxAbsValue = 1e12;
        private RealMath? realMath;

        public bool IsRealMathInitialized => realMath != null;

        public double ParseInput(string input, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException($"Поле '{fieldName}' не може бути порожнім.");
            }

            string normalized = input.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                throw new FormatException($"Поле '{fieldName}' містить некоректне число: \"{input.Trim()}\".");
            }

            ValidateOperand(value, fieldName);
            return value;
        }

        public double Add(double x, double y)
        {
            ValidateOperand(x, "X");
            ValidateOperand(y, "Y");
            EnsureInitialized();
            return ValidateResult(realMath!.Add(x, y));
        }

        public double Sub(double x, double y)
        {
            ValidateOperand(x, "X");
            ValidateOperand(y, "Y");
            EnsureInitialized();
            return ValidateResult(realMath!.Sub(x, y));
        }

        public double Mul(double x, double y)
        {
            ValidateOperand(x, "X");
            ValidateOperand(y, "Y");
            EnsureInitialized();
            return ValidateResult(realMath!.Mul(x, y));
        }

        public double Div(double x, double y)
        {
            ValidateOperand(x, "X");
            ValidateOperand(y, "Y");
            if (Math.Abs(y) < 1e-15)
            {
                throw new DivideByZeroException("Ділення на нуль заборонено (перевірено MathProxy).");
            }

            EnsureInitialized();
            return ValidateResult(realMath!.Div(x, y));
        }

        public double Pow(double x, double y)
        {
            ValidateOperand(x, "X");
            ValidateOperand(y, "Y");

            if (x == 0 && y <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(y), "Нуль не можна підносити до нуля або від'ємного степеня.");
            }

            if (x < 0 && Math.Abs(y - Math.Truncate(y)) > 1e-12)
            {
                throw new ArgumentOutOfRangeException(nameof(y), "Від'ємне число не можна підносити до дробового степеня в дійсних числах.");
            }

            if (Math.Abs(y) > 1000)
            {
                throw new OverflowException("Показник степеня Y занадто великий (допустимо |Y| <= 1000).");
            }

            EnsureInitialized();
            return ValidateResult(realMath!.Pow(x, y));
        }

        public double Sqrt(double x)
        {
            ValidateOperand(x, "X");
            if (x < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "Квадратний корінь із від'ємного числа не існує в дійсних числах.");
            }

            EnsureInitialized();
            return ValidateResult(realMath!.Sqrt(x));
        }

        public double Log(double x)
        {
            ValidateOperand(x, "X");
            if (x <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "Десятковий логарифм визначений лише для додатних чисел (X > 0).");
            }

            EnsureInitialized();
            return ValidateResult(realMath!.Log(x));
        }

        private void EnsureInitialized()
        {
            if (realMath == null)
            {
                realMath = new RealMath();
            }
        }

        private static void ValidateOperand(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new ArgumentException($"Операнд {name} не є скінченним числом.");
            }

            if (Math.Abs(value) > MaxAbsValue)
            {
                throw new ArgumentOutOfRangeException(name, $"Значення {name} виходить за допустимі межі (|число| <= 10^12).");
            }
        }

        private static double ValidateResult(double result)
        {
            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                throw new OverflowException("Переповнення обчислення: результат виходить за межі типу double.");
            }
            return result;
        }
    }
}

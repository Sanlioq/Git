namespace CarDecoratorApp
{
    public class Sedan : ICar
    {
        public string GetDescription()
        {
            return "Седан (базова комплектація)";
        }

        public double GetPrice()
        {
            return 22000;
        }

        public int GetMaxSpeed()
        {
            return 190;
        }
    }
}

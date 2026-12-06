namespace CarDecoratorApp
{
    public class Truck : ICar
    {
        public string GetDescription()
        {
            return "Вантажівка (базова комплектація)";
        }

        public double GetPrice()
        {
            return 48000;
        }

        public int GetMaxSpeed()
        {
            return 130;
        }
    }
}

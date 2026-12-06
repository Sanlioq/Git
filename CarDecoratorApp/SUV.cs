namespace CarDecoratorApp
{
    public class SUV : ICar
    {
        public string GetDescription()
        {
            return "Позашляховик SUV (базова комплектація)";
        }

        public double GetPrice()
        {
            return 34000;
        }

        public int GetMaxSpeed()
        {
            return 180;
        }
    }
}

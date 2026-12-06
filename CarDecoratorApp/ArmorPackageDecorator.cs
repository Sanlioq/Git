namespace CarDecoratorApp
{
    public class ArmorPackageDecorator : CarDecorator
    {
        public ArmorPackageDecorator(ICar car) : base(car)
        {
        }

        public override string GetDescription()
        {
            return wrappedCar.GetDescription() + " + Броньований пакет";
        }

        public override double GetPrice()
        {
            return wrappedCar.GetPrice() + 8000;
        }

        public override int GetMaxSpeed()
        {
            return wrappedCar.GetMaxSpeed() - 15;
        }
    }
}

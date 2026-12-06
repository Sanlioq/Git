namespace CarDecoratorApp
{
    public class SportSpoilerDecorator : CarDecorator
    {
        public SportSpoilerDecorator(ICar car) : base(car)
        {
        }

        public override string GetDescription()
        {
            return wrappedCar.GetDescription() + " + Спортивний спойлер";
        }

        public override double GetPrice()
        {
            return wrappedCar.GetPrice() + 1500;
        }

        public override int GetMaxSpeed()
        {
            return wrappedCar.GetMaxSpeed() + 12;
        }
    }
}

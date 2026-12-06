namespace CarDecoratorApp
{
    public class AutopilotDecorator : CarDecorator
    {
        public AutopilotDecorator(ICar car) : base(car)
        {
        }

        public override string GetDescription()
        {
            return wrappedCar.GetDescription() + " + Автопілот та GPS";
        }

        public override double GetPrice()
        {
            return wrappedCar.GetPrice() + 3200;
        }

        public override int GetMaxSpeed()
        {
            return wrappedCar.GetMaxSpeed();
        }
    }
}

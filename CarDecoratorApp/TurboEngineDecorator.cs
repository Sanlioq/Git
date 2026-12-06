namespace CarDecoratorApp
{
    public class TurboEngineDecorator : CarDecorator
    {
        public TurboEngineDecorator(ICar car) : base(car)
        {
        }

        public override string GetDescription()
        {
            return wrappedCar.GetDescription() + " + Турбодвигун";
        }

        public override double GetPrice()
        {
            return wrappedCar.GetPrice() + 4500;
        }

        public override int GetMaxSpeed()
        {
            return wrappedCar.GetMaxSpeed() + 35;
        }
    }
}

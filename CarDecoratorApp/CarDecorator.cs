namespace CarDecoratorApp
{
    public abstract class CarDecorator : ICar
    {
        protected ICar wrappedCar;

        public CarDecorator(ICar car)
        {
            wrappedCar = car;
        }

        public ICar GetWrappedCar()
        {
            return wrappedCar;
        }

        public virtual string GetDescription()
        {
            return wrappedCar.GetDescription();
        }

        public virtual double GetPrice()
        {
            return wrappedCar.GetPrice();
        }

        public virtual int GetMaxSpeed()
        {
            return wrappedCar.GetMaxSpeed();
        }
    }
}

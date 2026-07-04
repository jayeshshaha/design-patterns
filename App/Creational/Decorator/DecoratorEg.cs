namespace App.Creational.Decorator
{
    public interface ICoffee
    {
        string GetDescription();
        double GetCost();
    }

    public class PlainCoffee : ICoffee
    {
        public double GetCost()
        {
            return 50;
        }

        public string GetDescription()
        {
            return "Plain coffee";
        }
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee coffee;
        public CoffeeDecorator(ICoffee coffee)
        {
            this.coffee = coffee;
        }

        public abstract double GetCost();
        public abstract string GetDescription();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee)
        {

        }
        public override double GetCost()
        {
            return coffee.GetCost() + 10;
        }

        public override string GetDescription()
        {
            return coffee.GetDescription() + ", Milk";
        }
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee)
        {

        }
        public override double GetCost()
        {
            return coffee.GetCost() + 5;
        }

        public override string GetDescription()
        {
            return coffee.GetDescription() + ", Sugar";
        }
    }
    internal class DecoratorEg
    {
        public static void Run()
        {
            ICoffee coffee = new PlainCoffee();
            coffee = new MilkDecorator(coffee);
            coffee = new SugarDecorator(coffee);
            Console.WriteLine(coffee.GetCost());
            Console.WriteLine(coffee.GetDescription());
        }
    }
}

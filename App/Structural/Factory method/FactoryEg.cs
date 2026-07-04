namespace App.Structural.Factory_method
{
    public interface ICar
    {
        void Manufacture();
    }

    public class Sedan : ICar
    {
        public void Manufacture()
        {
            Console.WriteLine("Sedan Manufactured");
        }
    }
    public class SUV : ICar
    {
        public void Manufacture()
        {
            Console.WriteLine("SUV Manufactured");
        }
    }

    internal class CarFactory
    {
        public static ICar CreateCar(string carType)
        {
            if(carType == "SUV")
            {
                return new SUV();
            }
            if (carType == "Sedan")
            {
                return new Sedan();
            }

            throw new ArgumentException("Invalid Car type");
        }
    }

    public class FactoryEg
    {
        public static void Run()
        {
            ICar car = CarFactory.CreateCar("SUV");
            car.Manufacture();
        }      
    }
}

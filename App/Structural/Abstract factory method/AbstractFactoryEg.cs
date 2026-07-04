namespace App.Structural.Abstract_factory_method
{

    // Abstract Products  -------------------
    public interface IBike
    {
        void ManufactureBike();
    }

    public interface ICar
    {
        void ManufactureCar();
    }


    // Abstract Factory -------------------
    public interface IVehicleCompany
    {
        ICar GetCar();
        IBike GetBike();
    }


    // Concrete Products -------------------
    public class HondaBike : IBike
    {
        public void ManufactureBike()
        {
            Console.WriteLine("Honda bike manufactured");
        }
    }

    public class HondaCar : ICar
    {
        public void ManufactureCar()
        {
            Console.WriteLine("Honda car manufactured");
        }
    }

    public class SuzukiBike : IBike
    {
        public void ManufactureBike()
        {
            Console.WriteLine("Suzuki bike manufactured");
        }
    }

    public class SuzukiCar : ICar
    {
        public void ManufactureCar()
        {
            Console.WriteLine("Suzuki car manufactured");
        }
    }

    // Concrete Factories -------------------

    public class Honda : IVehicleCompany
    {
        public IBike GetBike()
        {
            return new HondaBike();
        }
        public ICar GetCar()
        {
            return new HondaCar();
        }
    }

    public class Suzuki : IVehicleCompany
    {
        public IBike GetBike()
        {
            return new SuzukiBike();
        }
        public ICar GetCar()
        {
            return new SuzukiCar();
        }
    }

    public class AbstractFactoryEg
    {
        public static void Run()
        {
            IVehicleCompany company = new Honda();
            ICar car = company.GetCar();
            IBike bike = company.GetBike();
        }
    }
}

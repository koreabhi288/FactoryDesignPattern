using System;

namespace FactoryDesignPattern
{
    // Product Interface
    interface IVehicle
    {
        void ShowVehicle();
    }

    // Concrete Product 1
    class Car : IVehicle
    {
        public void ShowVehicle()
        {
            Console.WriteLine("Car Created");
        }
    }

    // Concrete Product 2
    class Bike : IVehicle
    {
        public void ShowVehicle()
        {
            Console.WriteLine("Bike Created");
        }
    }

    // Factory Class
    internal class factoryDesign
    {
        public static IVehicle GetVehicle(string type)
        {
            if (type == "Car")
            {
                return new Car();
            }
            else if (type == "Bike")
            {
                return new Bike();
            }
            else
            {
                return null;
            }
        }
    }
}
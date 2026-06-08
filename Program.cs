using System;

namespace FactoryDesignPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            IVehicle v1 = factoryDesign.GetVehicle("Car");
            v1.ShowVehicle();

            IVehicle v2 = factoryDesign.GetVehicle("Bike");
            v2.ShowVehicle();
        }
    }
}
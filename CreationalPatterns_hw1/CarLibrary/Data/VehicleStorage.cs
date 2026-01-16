using VehicleLibrary.VehicleObjects;

namespace VehicleLibrary.Data
{
    public class VehicleStorage
    {
        private readonly List<Vehicle> _cars = [];
        public void Add(Vehicle car)
        {
            _cars.Add(car);
        }
        public void Remove(Vehicle car)
        {
            _cars.Remove(car);
        }

        public void PrintCars()
        {
            foreach (var car in _cars) Console.WriteLine(car);
        }
    }
}

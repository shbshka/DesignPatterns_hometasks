using VehicleLibrary.VehicleObjects;
using VehicleLibrary.Enums;
using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleBuilders
{
    public class CarBuilder : IVehicleBuilder<Car>
    {
        private double _weight, _length, _maxSpeed;
        private WheelDrive _wheelDrive = WheelDrive.Front;
        private VehicleClass _class = VehicleClass.Sedan;
        private string _brand = "Original", _color = "Black";


        public CarBuilder SetBrand(string brand) { _brand = brand; return this; }
        public CarBuilder SetWeight(double weight) { _weight = weight; return this; }
        public CarBuilder SetLength(double length) { _length = length; return this; }
        public CarBuilder SetMaxSpeed(double maxSpeed) { _maxSpeed = maxSpeed; return this; }
        public CarBuilder SetDrive(WheelDrive wheelDrive) { _wheelDrive = wheelDrive; return this; }
        public CarBuilder SetClass(VehicleClass vehicleClass) { _class = vehicleClass; return this; }
        public CarBuilder SetColor(string color) { _color = color; return this; }

        public Car Build() => new()
        {
            Brand = _brand,
            Weight = _weight,
            Length = _length,
            MaxSpeed = _maxSpeed,
            WheelDrive = _wheelDrive,
            Class = _class,
            Color = _color
        };
    }
}

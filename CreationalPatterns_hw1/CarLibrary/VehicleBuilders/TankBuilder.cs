using VehicleLibrary.VehicleObjects;
using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleBuilders
{
    public class TankBuilder : IVehicleBuilder<Tank>
    {
        private double _weight, _length, _maxSpeed, _projectileCaliber;
        private int _shotsPerMinute, _crewSize;
        private string _brand = "Original";

        public TankBuilder SetBrand(string brand) { _brand = brand; return this; }
        public TankBuilder SetWeight(double weight) { _weight = weight; return this; }
        public TankBuilder SetLength(double length) { _length = length; return this; }
        public TankBuilder SetMaxSpeed(double maxSpeed) { _maxSpeed = maxSpeed; return this; }
        public TankBuilder SetProjectileCaliber(double projectileCaliber) { _projectileCaliber = projectileCaliber; return this; }
        public TankBuilder SetShotsPerMinute(int shotsPerMinute) { _shotsPerMinute = shotsPerMinute; return this; }
        public TankBuilder SetCrewSize(int crewSize) { _crewSize = crewSize; return this; }

        public Tank Build() => new()
        {
            Brand = _brand,
            Weight = _weight,
            Length = _length,
            MaxSpeed = _maxSpeed,
            ProjectileCaliber = _projectileCaliber,
            ShotsPerMinute = _shotsPerMinute,
            CrewSize = _crewSize,
        };
    }
}

using VehicleLibrary.Enums;
using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleObjects
{
    public class Car : Vehicle, IPrototype<Car>
    {
        public WheelDrive WheelDrive { get; init; }
        public VehicleClass Class { get; init; }
        public string Color { get; init; } = string.Empty;

        public Car Clone()
        {
            Car clonedVehicle = (Car)this.MemberwiseClone();
            return clonedVehicle;
        }
        public override string ToString()
        {
            return base.ToString() + $";\nDrive type: {this.WheelDrive} Car class: {this.Class} Color: {this.Color}";
        }
    }
}

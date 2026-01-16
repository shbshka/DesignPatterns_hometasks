using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleObjects
{
    public abstract class Vehicle
    {
        public string Brand { get; init; } = string.Empty;
        public double Weight { get; init; }
        public double Length { get; init; }
        public double MaxSpeed { get; init; }
        public override string ToString()
        {
            return $"---{GetType().Name} ({this.Brand}) info---\nWeight: {this.Weight}tons Length: {this.Length}m Max Speed: {this.MaxSpeed}km/h";
        }
    }
}

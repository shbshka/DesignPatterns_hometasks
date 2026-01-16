using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleObjects
{
    public class Tank: Vehicle, IPrototype<Tank>
    {
        public double ProjectileCaliber { get; init; }
        public int ShotsPerMinute { get; init; }
        public int CrewSize { get; init; }

        public Tank Clone()
        {
            Tank clonedTank = (Tank)this.MemberwiseClone();
            return clonedTank;
        }
        public override string ToString()
        {
             return base.ToString() + $";\nCaliber: {this.ProjectileCaliber}  RPM (shooting speed): {this.ShotsPerMinute} per minute  Crew Size: {this.CrewSize}";
        }
    }
}

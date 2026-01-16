using VehicleLibrary.Interfaces;

namespace VehicleLibrary.VehicleObjects
{
    public class Cargo : Vehicle, IPrototype<Cargo>
    {
        public double Tonnage { get; init; }
        public double TankVolume { get; init; }
        public int AxlesAmount { get; init; }

        public Cargo Clone()
        {
            Cargo clonedCargo = (Cargo)this.MemberwiseClone();
            return clonedCargo;
        }
        public override string ToString()
        {
            return base.ToString() + $";\nTonnage: {this.Tonnage} Tank volume: {this.TankVolume} Axles amount: {this.AxlesAmount}";
        }
    }
}

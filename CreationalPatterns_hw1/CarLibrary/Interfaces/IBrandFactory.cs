using VehicleLibrary.VehicleObjects;

namespace VehicleLibrary.Interfaces
{
    public interface IBrandFactory
    {
        Vehicle CloneExisting(string carBrand);
        Vehicle BuildFromExisting(string carBrand, Action<IVehicleBuilder<Vehicle>> makeChanges);
    }
}

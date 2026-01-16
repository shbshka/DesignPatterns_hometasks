namespace VehicleLibrary.Interfaces
{
    public interface IVehicleBuilder<out T>
    {
        T Build();
    }
}

namespace VehicleLibrary.Interfaces
{
    internal interface IPrototype<out T>
    {
        T Clone(); 
    }
}

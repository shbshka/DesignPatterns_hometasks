using VehicleLibrary.Data;
using VehicleLibrary.VehicleBuilders;
using VehicleLibrary.VehicleObjects;
using VehicleLibrary.Interfaces;

namespace VehicleLibrary.Factories
{
    public class BrandFactory : IBrandFactory
    {
        public Vehicle CloneExisting(string carBrand)
        {
            VehicleExamples.Examples.TryGetValue(carBrand, out var car);
            return car switch
            {
                Car v => v.Clone(),
                Cargo c => c.Clone(),
                Tank t => t.Clone(),
                _ => throw new NotSupportedException(),
            };
        }

        public Vehicle BuildFromExisting(string carBrand, Action<IVehicleBuilder<Vehicle>> makeChanges)
        {
            var car = CloneExisting(carBrand);
            IVehicleBuilder<Vehicle> builder = car switch
            {
                Car => new CarBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),

                Cargo => new CargoBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),

                Tank => new TankBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),
                _ => throw new NotSupportedException(),
            };

            makeChanges?.Invoke(builder);
            return builder.Build();
        }
    }
}

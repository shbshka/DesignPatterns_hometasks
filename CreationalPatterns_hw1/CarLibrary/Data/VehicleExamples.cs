using VehicleLibrary.VehicleObjects;
using VehicleLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
namespace VehicleLibrary.Data
{
    public static class VehicleExamples
    {
        private static readonly Dictionary<string, Vehicle> _examples = new()
        {
            ["Audi"] = new Car { Brand = "Audi", Weight = 0.75, Length = 4.6, MaxSpeed = 240, WheelDrive = WheelDrive.Front, Class = VehicleClass.Coupe, Color = "Black" },
            ["Honda"] = new Car { Brand = "Honda", Weight = 0.7, Length = 4.8, MaxSpeed = 250, WheelDrive = WheelDrive.Front, Class = VehicleClass.Hatchback, Color = "Crimson" },
            ["Tesla"] = new Car { Brand = "Tesla", Weight = 1.0, Length = 4.7, MaxSpeed = 250, WheelDrive = WheelDrive.Back, Class = VehicleClass.Sedan, Color = "Awful" },
            ["Volvo"] = new Cargo { Brand = "Volvo", Weight = 4, Length = 7.5, MaxSpeed = 140, Tonnage = 12, TankVolume = 300, AxlesAmount = 3 },
            ["Man"] = new Cargo { Brand = "Man", Weight = 3.9, Length = 7.0, MaxSpeed = 135, Tonnage = 10, TankVolume = 280, AxlesAmount = 3 },
            ["Scania"] = new Cargo { Brand = "Scania", Weight = 5, Length = 14.0, MaxSpeed = 140, Tonnage = 30, TankVolume = 320, AxlesAmount = 5 },
            ["Abrams"] = new Tank { Brand = "Abrams", Weight = 30, Length = 9.5, MaxSpeed = 70, ProjectileCaliber = 120, ShotsPerMinute = 10, CrewSize = 3 },
            ["Merkava"] = new Tank { Brand = "Merkava", Weight = 35, Length = 9.0, MaxSpeed = 65, ProjectileCaliber = 120, ShotsPerMinute = 9, CrewSize = 3 },
            ["Tiger"] = new Tank { Brand = "Tiger", Weight = 28, Length = 8.5, MaxSpeed = 45, ProjectileCaliber = 80, ShotsPerMinute = 6, CrewSize = 5 }
        };

        public static Dictionary<string, Vehicle> Examples { get => _examples; }
    }
}

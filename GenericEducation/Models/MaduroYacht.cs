using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public class MaduroYacht : Ship
    {
        public override float FuelConsumption { get; set; } = 1f;
        public override float FuelCapacity { get; set; } = 2000;
        public override float MaxSpeed { get; set; } = 300;
        public override int Reliability { get; set; } = 100;
        public override float Weight { get; set; } = 80000;
        public override string Name { get; set; } = "Maduro";
    }
}

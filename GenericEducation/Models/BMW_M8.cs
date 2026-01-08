using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public class BMW_M8 : Car
    {

        public override float FuelConsumption { get; set; } = 0.1f;
        public override float FuelCapacity { get; set; } = 12;
        public override float MaxSpeed { get; set; } = 260;
        public override int Reliability { get; set; } = 91;
        public override float Weight { get; set; } = 2130;
        public override string Name { get; set; } = "BMW_M8";
        public override Brand Brand { get; set; }
    }
}

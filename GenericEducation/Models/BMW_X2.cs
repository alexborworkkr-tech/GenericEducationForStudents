using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    internal class BMW_X2 : Car
    {
        public override Brand Brand { get; set; }
        public override float FuelConsumption { get; set; } = 0.8f;
        public override float FuelCapacity { get; set; } = 10;
        public override float MaxSpeed { get; set; } = 215;
        public override int Reliability { get; set; } = 90;
        public override float Weight { get; set; } = 4000;
        public override string Name { get; set; } = "BMWX2";
    }
}


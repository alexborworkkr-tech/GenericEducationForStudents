using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace GenericEducation.Models
{
    public class F16 : Plane
    {
        public override float FuelCapacity { get; set; } = 30;
        public override float MaxSpeed { get; set; } = 1300;
        public override float FuelConsumption { get; set; } = 0.5f;
        public override string Name { get; set; } = "F16";
        public override int Reliability { get; set; } = 99;
        public override float Weight { get; set; } = 15;
    }
}

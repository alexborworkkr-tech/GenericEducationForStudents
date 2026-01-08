using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace GenericEducation.Models
{
    public abstract class Car : HeavyVehichle
    {
        public string GovermentNumber { get; set; }
        public abstract Brand Brand { get; set; }
    }
}

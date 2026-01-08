using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace GenericEducation.Models
{
    public class Car
    {
        public string GovermentNumber;
        public string Name;
        public Brand Brand;
        public int Reliability;
        public float FuelConsumption;
        public float FuelCapacity;
        public float CurrentFuel;

        public int DrivenDistance { get; private set; }

        private void Build()
        {
        }

        private void Destroy()
        {

        }

        public bool Drive()
        {
            CurrentFuel = CurrentFuel - FuelConsumption;
            if (CurrentFuel <= 0)
                return false;

            DrivenDistance += 1;
            return true;
        }
    }

}

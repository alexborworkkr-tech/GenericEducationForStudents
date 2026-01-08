using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public abstract class HeavyVehichle
    {
        public int Id { get; set; }
        public float CurrentFuel { get; set; }
        public float DrivenDistance { get; set; }

        public abstract float FuelConsumption { get; set; }
        public abstract float FuelCapacity { get; set; }
        public abstract float MaxSpeed { get; set; }
        public abstract int Reliability { get; set; }
        public abstract float Weight { get; set; }
        public abstract string Name { get; set; }


        public virtual bool Drive()
        {
            if (CurrentFuel - FuelConsumption <= 0)
            {
                return false;
            }
            else
            {
                CurrentFuel -= FuelConsumption;
                DrivenDistance += MaxSpeed;
                return true;
            }
        }
    }
}


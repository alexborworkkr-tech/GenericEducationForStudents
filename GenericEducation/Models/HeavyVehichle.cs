using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public abstract class HeavyVehichle
    {
        public int Id { get; set; }

        /// <summary>
        /// litres
        /// </summary>
        public float CurrentFuel { get; set; }

        /// <summary>
        /// km
        /// </summary>
        public float DrivenDistance { get; set; }

        /// <summary>
        /// litres per hour
        /// </summary>
        public abstract float FuelConsumption { get; set; }

        /// <summary>
        /// litres
        /// </summary>
        public abstract float FuelCapacity { get; set; }

        /// <summary>
        /// km
        /// </summary>
        public abstract float MaxSpeed { get; set; }

        /// <summary>
        /// percent (from 1 to 100) 
        /// </summary>
        public abstract int Reliability { get; set; }

        /// <summary>
        /// kg
        /// </summary>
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


using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public class Factory
    {
        private static int idcounter = 0;
        public T Build<T>() where T : HeavyVehichle, new() 
        {
            var instance = new T();
            idcounter += 1;
            instance.Id = idcounter;
            instance.CurrentFuel = instance.FuelCapacity;
            return instance;

        }

        //public static void KindEntryPoint()
        //{
        //    var factory = new Factory();
        //    var car = factory.Build<Car>();
        //    var plane = factory.Build<Plane>();
        //    var ship = factory.Build<Ship>();
        //    var ship2 = factory.Build<Ship>();
        //}
    }
}

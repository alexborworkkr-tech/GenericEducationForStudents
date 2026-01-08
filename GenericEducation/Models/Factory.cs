using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation.Models
{
    public class Factory
    {
        /// <summary>
        /// Сбилдить машину
        /// </summary>
        public Car BuildCar()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// To build a plane
        /// </summary>
        public Plane BuildPlane()
        {
            throw new NotImplementedException();
        }

        public Ship BuildShip()
        {
            throw new NotImplementedException();
        }

        public T Build<T>() where T : new()
        {
            var instance = new T();
            return instance;
        }

        public static void KindEntryPoint()
        {
            var factory = new Factory();
            var car = factory.Build<Car>();
            var plane = factory.Build<Plane>();
            var ship = factory.Build<Ship>();
        }
    }
}

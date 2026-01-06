using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace GenericEducation.Models
{
    public class Brand
    {
        public int Id;
        public string Name;
        public string CountryCode;
    }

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

    public class Game
    {
        public static void Run()
        {
            var bmw = new Brand
            {
                Name = "BMW",
                Id = 12345,
                CountryCode = "GR",
            };

            var AutoVAZ = new Brand
            {
                Name = "VAZ",
                Id = 040609,
                CountryCode = "RU",
            };

            var cars = new List<Car>();

            var bmwx2 = new Car()
            {
                Name = "X2",
                FuelCapacity = 10,
                CurrentFuel = 10,
                GovermentNumber = "AAA123",
                FuelConsumption = 0.8f,
                Brand = bmw,
                Reliability = 90,
            };
            cars.Add(bmwx2);

            var bmwM43 = new Car
            {
                Name = "M43",
                FuelCapacity = 12,
                CurrentFuel = 12,
                GovermentNumber = "GMO456",
                FuelConsumption = 0.9f,
                Brand = bmw,
                Reliability = 87,
            };
            cars.Add(bmwM43);

            var VAZ = new Car
            {
                Name = "Tabletka",
                FuelCapacity = 20,
                CurrentFuel = 20,
                GovermentNumber = "RUS228",
                FuelConsumption = 1f,
                Brand = AutoVAZ,
                Reliability = 20,
            };
            cars.Add(VAZ);

            var rand = new Random();
            int i = 0;
            while (true)
            {
                Console.WriteLine($"Началась иттерация цикла #{i}");
                int drivingCars = 0;
                foreach (var car in cars)
                {
                    int random = rand.Next(0, 100);
                    int temp = 100 - car.Reliability;

                    if (random < temp)
                    {
                        car.CurrentFuel -= 0.5f;
                    }
                    bool IsDriven = car.Drive();

                    if (IsDriven)
                    {
                        Console.WriteLine($"Машина {car.Name} едет");
                        drivingCars++;
                    }
                    else
                    {
                        Console.WriteLine($"Машина {car.Name} Заглохла, кончилось топливо");
                    }
                }
                if (drivingCars == 0)
                {
                    Console.WriteLine("Ни одна машина не едет");
                    break;
                }
                Console.WriteLine("Закончалась иттерация цикла\n");
                i++;
            }
            Console.WriteLine();
            Console.WriteLine($"BMW X2 проехала             : {bmwx2.DrivenDistance}");
            Console.WriteLine($"BMW M43 проехала            : {bmwM43.DrivenDistance}");
            Console.WriteLine($"AutoVAZ Tabletka проехала   : {VAZ.DrivenDistance}");
        }
    }
}

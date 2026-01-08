using GenericEducation.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GenericEducation
{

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

            var vehicles = new List<HeavyVehichle>();
            var factory = new Factory();


            //var bmwx2 = new Car()
            //{
            //    Name = "X2",
            //    FuelCapacity = 10,
            //    CurrentFuel = 10,
            //    GovermentNumber = "AAA123",
            //    FuelConsumption = 0.8f,
            //    Brand = bmw,
            //    Reliability = 90,
            //};
            //vehicles.Add(bmwx2);

            //var bmwM43 = new Car
            //{
            //    Name = "M43",
            //    FuelCapacity = 12,
            //    CurrentFuel = 12,
            //    GovermentNumber = "GMO456",
            //    FuelConsumption = 0.9f,
            //    Brand = bmw,
            //    Reliability = 87,
            //};
            //vehicles.Add(bmwM43);

            var newBMW = factory.Build<BMW_M8>();
            vehicles.Add(newBMW);

            var f16 = factory.Build<F16>();
            vehicles.Add(f16);

            var maduroYacht = factory.Build<MaduroYacht>();
            vehicles.Add(maduroYacht);

            //var VAZ = new Car
            //{
            //    Name = "Tabletka",
            //    FuelCapacity = 20,
            //    CurrentFuel = 20,
            //    GovermentNumber = "RUS228",
            //    FuelConsumption = 1f,
            //    Brand = AutoVAZ,
            //    Reliability = 20,
            //};
            //vehicles.Add(VAZ);

            var rand = new Random();
            int i = 0;
            while (true)
            {
                Console.WriteLine($"Началась иттерация цикла #{i}");
                int drivingCars = 0;
                foreach (var car in vehicles)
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
            foreach (var vehicle in vehicles)
            {
                Console.WriteLine($"Транспорт {vehicle.Name} преодолел дистанцию {vehicle.DrivenDistance}");
            }
            //Console.WriteLine($"BMW X2 проехала             : {bmwx2.DrivenDistance}");
            //Console.WriteLine($"BMW M43 проехала            : {bmwM43.DrivenDistance}");
            //Console.WriteLine($"AutoVAZ Tabletka проехала   : {VAZ.DrivenDistance}");
        }
    }
}

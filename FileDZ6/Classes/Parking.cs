using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileDZ6.Classes
{
    // Класс, представляющий парковку
    class Parking
    {
        // Свойства
        public string Name { get; set; } // Название парковки (чтение-запись)
        public int Capacity { get; private set; } // Вместимость (только чтение)
        public decimal HourlyRate { get; set; } // Почасовая ставка (чтение-запись)
        public List<Vehicle> ParkedVehicles { get; private set; } = new List<Vehicle>(); // Список припаркованных ТС (только чтение, инициализируется)
        // Конструктор
        public Parking(string name, int capacity, decimal hourlyRate)
        {
            Name = name;
            Capacity = capacity;
            HourlyRate = hourlyRate;
        }
        // Метод для парковки ТС
        public void ParkVehicle(Vehicle vehicle)
        {
            if (ParkedVehicles.Count < Capacity)
            {
                ParkedVehicles.Add(vehicle);
                Console.WriteLine($"Автомобиль с номером {vehicle.LicensePlate} припаркован на парковке {Name}.");
            }
            else
            {
                Console.WriteLine($"Парковка {Name} заполнена. Невозможно припарковать автомобиль с номером {vehicle.LicensePlate}.");
            }
        }
        // Метод для выезда
        public void RemoveVehicle(string licensePlate)
        {
            Vehicle vehicleToRemove = ParkedVehicles.FirstOrDefault(v => v.LicensePlate == licensePlate);
            if (vehicleToRemove != null)
            {
                ParkedVehicles.Remove(vehicleToRemove);
                decimal cost = vehicleToRemove.CalculateParkingCost(HourlyRate);
                Console.WriteLine($"Автомобиль с номером {licensePlate} выехал с парковки {Name}. Стоимость парковки: {cost}.");
            }
            else
            {
                Console.WriteLine($"Автомобиль с номером {licensePlate} не найден на парковке {Name}.");
            }
        }
        // Метод для получения информации о парковке
        public string GetParkingInfo()
        {
            return $"Парковка: {Name}, Вместимость: {Capacity}, Почасовая ставка: {HourlyRate}, Количество припаркованных ТС: {ParkedVehicles.Count}";
        }
        // Метод для изменения почасовой ставки
        public void ChangeHourlyRate(decimal newRate)
        {
            HourlyRate = newRate;
            Console.WriteLine($"Почасовая ставка на парковке {Name} изменена на {newRate}.");
        }
        // Метод для вывода списка припаркованных ТС
        public void ListParkedVehicles()
        {
            if (ParkedVehicles.Count == 0)
            {
                Console.WriteLine($"На парковке {Name} нет припаркованных автомобилей.");
            }
            else
            {
                Console.WriteLine($"Список автомобилей, припаркованных на парковке {Name}:");
                foreach (var vehicle in ParkedVehicles)
                {
                    Console.WriteLine(vehicle.GetVehicleInfo());
                }
            }
        }
        // Метод для чтения данных о машинах из файла
        public void LoadVehiclesFromFile(string filePath)
        {
            try
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] data = line.Split(',');

                    if (data.Length == 5 && data[0] == "Car")
                    {
                        // Создание объекта Car на основе данных из файла
                        string licensePlate = data[1].Trim();
                        string model = data[2].Trim();
                        string color = data[3].Trim();
                        int numberOfDoors = int.Parse(data[4].Trim());

                        Car car = new Car(licensePlate, model, color, numberOfDoors);
                        ParkVehicle(car);
                    }
                    else if (data.Length == 5 && data[0] == "Truck")
                    {
                        // Создание объекта Truck на основе данных из файла
                        string licensePlate = data[1].Trim();
                        string model = data[2].Trim();
                        string color = data[3].Trim();
                        double loadCapacity = double.Parse(data[4].Trim());

                        Truck truck = new Truck(licensePlate, model, color, loadCapacity);
                        ParkVehicle(truck);
                    }
                    else
                    {
                        Console.WriteLine($"Неверный формат строки в файле: {line}");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл не найден: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении данных из файла: {ex.Message}");
            }
        }
    }
}

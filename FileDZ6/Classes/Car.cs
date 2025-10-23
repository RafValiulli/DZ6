using FileDZ6.Enum;
using System;

namespace FileDZ6.Classes
{
    // Класс легкового автомобиля, наследник Vehicle
    class Car : Vehicle
    {
        // Свойство, специфичное для легкового автомобиля
        public int NumberOfDoors { get; set; }
        // Реализация абстрактного свойства Type
        public override VehicleType Type => VehicleType.Car;
        // Конструктор 1
        public Car(string licensePlate, string model, string color, int numberOfDoors) : base(licensePlate, model, color)
        {
            NumberOfDoors = numberOfDoors;
        }
        // Конструктор 2
        public Car(string licensePlate, string model, string color) : this(licensePlate, model, color, 4) { }
        // Реализация абстрактного метода CalculateParkingCost
        public override decimal CalculateParkingCost(decimal hourlyRate)
        {
            TimeSpan parkingDuration = DateTime.Now - EntryTime;
            double hours = parkingDuration.TotalHours;
            return hourlyRate * (decimal)hours;
        }
        // Переопределение метода GetVehicleInfo
        public override string GetVehicleInfo()
        {
            return $"{base.GetVehicleInfo()}, Тип: Легковой автомобиль, Количество дверей: {NumberOfDoors}";
        }
    }
}

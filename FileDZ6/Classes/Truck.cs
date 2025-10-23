using FileDZ6.Enum;
using System;

namespace FileDZ6.Classes
{
    // Класс грузовика, наследник Vehicle
    class Truck : Vehicle
    {
        // Свойство, специфичное для грузовика
        public double LoadCapacity { get; set; }
        // Реализация абстрактного свойства Type
        public override VehicleType Type => VehicleType.Truck;
        // Конструктор 1
        public Truck(string licensePlate, string model, string color, double loadCapacity) : base(licensePlate, model, color)
        {
            LoadCapacity = loadCapacity;
        }
        // Конструктор 2
        public Truck(string licensePlate, string model, string color) : this(licensePlate, model, color, 5.0) { } // Стандартная грузоподъемность 5 тонн
        // Реализация абстрактного метода CalculateParkingCost (более высокая ставка)
        public override decimal CalculateParkingCost(decimal hourlyRate)
        {
            TimeSpan parkingDuration = DateTime.Now - EntryTime;
            double hours = parkingDuration.TotalHours;
            return 2 * hourlyRate * (decimal)hours; // Грузовики платят вдвое больше
        }
        // Переопределение метода GetVehicleInfo
        public override string GetVehicleInfo()
        {
            return $"{base.GetVehicleInfo()}, Тип: Грузовик, Грузоподъемность: {LoadCapacity} тонн";
        }
    }
}

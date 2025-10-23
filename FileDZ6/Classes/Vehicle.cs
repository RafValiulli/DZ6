using FileDZ6.Enum;
using System;

namespace FileDZ6.Classes
{
    // Абстрактный класс, представляющий транспортное средство
    abstract class Vehicle
    {
        // Свойства
        public string LicensePlate { get; set; } // Номерной знак (чтение-запись)
        public string Model { get; set; } // Модель (чтение-запись)
        public string Color { get; set; } // Цвет (чтение-запись)
        public abstract VehicleType Type { get; } // Тип ТС (только чтение, определяется в наследниках)
        public DateTime EntryTime { get; set; } // Время въезда (чтение-запись)
        // Конструктор
        public Vehicle(string licensePlate, string model, string color)
        {
            LicensePlate = licensePlate;
            Model = model;
            Color = color;
            EntryTime = DateTime.Now;
        }
        // Абстрактный метод для расчета стоимости парковки (реализуется в наследниках)
        public abstract decimal CalculateParkingCost(decimal hourlyRate);

        // Виртуальный метод для получения информации о ТС
        public virtual string GetVehicleInfo()
        {
            return $"Номер: {LicensePlate}, Модель: {Model}, Цвет: {Color}, Время въезда: {EntryTime}";
        }
        // Метод для изменения цвета ТС
        public void ChangeColor(string newColor)
        {
            Color = newColor;
            Console.WriteLine($"Цвет автомобиля с номером {LicensePlate} изменен на {newColor}.");
        }
        // Метод для вывода сообщения о въезде
        public void AnnounceEntry()
        {
            Console.WriteLine($"Автомобиль с номером {LicensePlate} въехал на парковку в {EntryTime}.");
        }
    }
}

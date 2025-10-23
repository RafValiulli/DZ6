using System;
using FileDZ6.Classes;

namespace FileDZ6
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создание парковки
            Parking myParking = new Parking("Центральная парковка", 10, 5.0m);
            Console.WriteLine(myParking.GetParkingInfo());

            // Чтение данных о машинах из файла
            myParking.LoadVehiclesFromFile("vehicles.txt");

            // Создание объектов Car и Truck
            Car car1 = new Car("А123BC77", "Toyota Camry", "Синий", 4);
            Truck truck1 = new Truck("К789МН99", "Lada Kalina", "Белый", 20.0);

            // Демонстрация работы методов
            car1.AnnounceEntry();
            truck1.AnnounceEntry();

            // Парковка автомобилей
            myParking.ParkVehicle(car1);
            myParking.ParkVehicle(truck1);
            Console.WriteLine(myParking.GetParkingInfo());

            myParking.ListParkedVehicles();

            car1.ChangeColor("Красный");
            Console.WriteLine(car1.GetVehicleInfo());

            // Выезд автомобиля и расчет стоимости
            myParking.RemoveVehicle("А123BC77");
            Console.WriteLine(myParking.GetParkingInfo());

            // Изменение почасовой ставки
            myParking.ChangeHourlyRate(7.5m);
            Console.WriteLine(myParking.GetParkingInfo());

            // Дополнительные примеры
            Car car2 = new Car("X001YZ123", "BMW X5", "Черный"); // Используем второй конструктор
            myParking.ParkVehicle(car2);
            Console.WriteLine(car2.GetVehicleInfo());

            Truck truck2 = new Truck("O777OO777", "Lada Kalina", "Серый", 10.5);
            myParking.ParkVehicle(truck2);
            Console.WriteLine(truck2.GetVehicleInfo());

            myParking.ListParkedVehicles();
        }
    }
}

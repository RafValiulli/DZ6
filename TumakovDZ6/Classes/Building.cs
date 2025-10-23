using System;

namespace TumakovDZ6.Classes
{
    // Домашнее задание 7.1 - Класс здание с уникальной генерацией номера здания
    class Building
    {
        private int buildingNumber;
        private double heightInMeters;
        private int floorsCount;
        private int apartmentsCount;
        private int entrancesCount;
        // Статический счетчик уникальных номеров зданий
        private static int lastBuildingNumber = 10000;
        public Building(double height, int floors, int apartments, int entrances)
        {
            this.buildingNumber = GenerateUniqueBuildingNumber();
            this.heightInMeters = height;
            this.floorsCount = floors;
            this.apartmentsCount = apartments;
            this.entrancesCount = entrances;
        }
        // Генерация уникального номера здания
        private int GenerateUniqueBuildingNumber()
        {
            return ++lastBuildingNumber;
        }
        // Расчёт дополнительной информации
        public double FloorHeight => heightInMeters / floorsCount;
        public int ApartmentsPerEntrance => apartmentsCount / entrancesCount;
        public int ApartmentsPerFloor => apartmentsCount / floorsCount;
        // Получение всей информации о здании
        public override string ToString()
        {
            return $"Здание номер {buildingNumber}\nВысота: {heightInMeters}м\nЭтажность: {floorsCount}\nКоличество квартир: {apartmentsCount}\nПодъездов: {entrancesCount}\nСредняя высота этажа: {Math.Round(FloorHeight, 2)}м\nКвартир в подъезде: {ApartmentsPerEntrance}\nКвартир на этаже: {ApartmentsPerFloor}";
        }
    }
}

using System;
using TumakovDZ6.Enum;
using TumakovDZ6.Classes;

namespace TumakovDZ6
{
    class Program
    {
        static void Main(string[] args)
        {
            // Тестируем упражнение 7.1
            Console.WriteLine("Тест упражнения 7.1");
            var account = new BankAccount(10000, AccountType.Saving);
            Console.WriteLine(account.GetInfo()); // Показываем информацию о счете
            Console.WriteLine("\n");
            // Тестируем упражнение 7.2
            Console.WriteLine("Тест упражнения 7.2");
            var firstAccount = new BankAccount(5000, AccountType.Saving);
            var secondAccount = new BankAccount(10000, AccountType.Current);
            Console.WriteLine(firstAccount.GetInfo()); // Номер счёта автоматически увеличен
            Console.WriteLine(secondAccount.GetInfo()); // Следующий номер увеличивается дальше
            Console.WriteLine("\n");
            // Тестируем упражнение 7.3
            Console.WriteLine("Тест упражнения 7.3");
            var extendedAccount = new ExtendedBankAccount(15000, AccountType.Saving);
            extendedAccount.AddFunds(5000);      // Пополняем счет
            extendedAccount.TryWithdraw(10000);  // Пробуем снять средства
            extendedAccount.TryWithdraw(15000);  // Ошибка, так как не хватает средств
            Console.WriteLine("\n");
            // Тестируем домашнее задание 7.1
            Console.WriteLine("Тест домашнего задания 7.1");
            var house = new Building(50, 10, 100, 4);
            Console.WriteLine(house.ToString()); // Полностью выводим всю информацию о доме
            Console.WriteLine("\n");
        }
    }
}

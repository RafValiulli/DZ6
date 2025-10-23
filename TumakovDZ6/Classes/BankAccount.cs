using System;
using TumakovDZ6.Enum;

namespace TumakovDZ6.Classes
{
    // Упражнение 7.1 + 7.2 - Класс банковский счёт с автоматической генерацией номера счёта
    class BankAccount
    {
        private long accountNumber;
        private decimal balance;
        private AccountType type;
        // Статический счетчик номеров счетов
        private static long nextAccountNumber = 1000;
        public BankAccount(decimal initialBalance, AccountType accountType)
        {
            this.accountNumber = GenerateUniqueAccountNumber();
            this.balance = initialBalance;
            this.type = accountType;
        }
        // Автоматически генерируем новый уникальный номер счёта
        private long GenerateUniqueAccountNumber()
        {
            return nextAccountNumber++;
        }
        // Методы для чтения и изменения баланса
        public void Deposit(decimal amount)
        {
            if (amount > 0)
                balance += amount;
        }
        public bool Withdraw(decimal amount)
        {
            if (balance >= amount && amount > 0)
            {
                balance -= amount;
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств.");
                return false;
            }
        }
        // Геттеры для отображения закрытых полей
        public string GetInfo()
        {
            return $"Номер счёта: {accountNumber}, Баланс: {balance}, Тип счёта: {type}";
        }
    }
}

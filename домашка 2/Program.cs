using System;

enum AccountType
{
    Current,
    Savings
}

// Структура: банковский счет
struct BankAccount
{
    public int Number;         // номер
    public AccountType Type;   // тип
    public decimal Balance;    // баланс
}

class Program
{
    static void Main()
    {
        // Переменная типа структуры
        BankAccount account;

        // Заполнение значениями
        account.Number = 123456789;
        account.Type = AccountType.Current;
        account.Balance = 15000.50m;

        // Печать результата
        Console.WriteLine("Номер счета: " + account.Number);
        Console.WriteLine("Тип счета:   " + account.Type);
        Console.WriteLine("Баланс:      " + account.Balance);
    }
}
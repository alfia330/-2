using System;
enum AccountType
{
    Current,   // текущий
    Savings    // сберегательный
}

class Program
{
    static void Main()
    {
        // Переменная типа перечисления
        AccountType type = AccountType.Savings;

        // Вывод на печать
        Console.WriteLine("Тип счета: " + type);
    }
}
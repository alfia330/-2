using System;

class Program
{
    static void Main()
    {
        Task1();
        Console.WriteLine();
        Task2();
        Console.WriteLine();
        Task3();
    }

    
    static void Task1()
    {
        Console.WriteLine("=== Задача 1: Типы данных ===");
        Console.WriteLine("Тип данных – максимальное значение – минимальное значение\n");

        Console.WriteLine($"sbyte   – {sbyte.MaxValue} – {sbyte.MinValue}");
        Console.WriteLine($"byte    – {byte.MaxValue} – {byte.MinValue}");
        Console.WriteLine($"short   – {short.MaxValue} – {short.MinValue}");
        Console.WriteLine($"ushort  – {ushort.MaxValue} – {ushort.MinValue}");
        Console.WriteLine($"int     – {int.MaxValue} – {int.MinValue}");
        Console.WriteLine($"uint    – {uint.MaxValue} – {uint.MinValue}");
        Console.WriteLine($"long    – {long.MaxValue} – {long.MinValue}");
        Console.WriteLine($"ulong   – {ulong.MaxValue} – {ulong.MinValue}");
        Console.WriteLine($"float   – {float.MaxValue} – {float.MinValue}");
        Console.WriteLine($"double  – {double.MaxValue} – {double.MinValue}");
        Console.WriteLine($"decimal – {decimal.MaxValue} – {decimal.MinValue}");
        Console.WriteLine($"char    – {(int)char.MaxValue} – {(int)char.MinValue}");
    }
    static void Task2()
    {
        Console.WriteLine("=== Задача 2: Данные пользователя ===");

        Console.Write("Введите имя: ");
        string name = Console.ReadLine();

        Console.Write("Введите город: ");
        string city = Console.ReadLine();

        Console.Write("Введите возраст: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Введите PIN-код: ");
        string pin = Console.ReadLine();

        Console.WriteLine("\n--- Информация о пользователе ---");
        Console.WriteLine($"Имя:     {name}");
        Console.WriteLine($"Город:   {city}");
        Console.WriteLine($"Возраст: {age}");
        Console.WriteLine($"PIN-код: {pin}");
    }
    static void Task3()
    {
        Console.WriteLine("=== Задача 3: Преобразование строки ===");

        Console.Write("Введите строку: ");
        string input = Console.ReadLine();

        string result = "";
        foreach (char c in input)
        {
            if (char.IsUpper(c))
                result += char.ToLower(c);
            else if (char.IsLower(c))
                result += char.ToUpper(c);
            else
                result += c;
        }

        Console.WriteLine("Результат: " + result);
    }
}
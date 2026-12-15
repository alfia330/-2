using System;
enum University
{
    KGU,   
    KAI,   
    KHTI   
}

struct Worker
{
    public string Name;      
    public University Uni;   
}

class Program
{
    static void Main()
    {
        Worker worker;
        worker.Name = "Иванов Иван";
        worker.Uni = University.KAI;
        Console.WriteLine("Имя: " + worker.Name);
        Console.WriteLine("ВУЗ: " + worker.Uni);
    }
}
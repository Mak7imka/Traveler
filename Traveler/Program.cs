using System;
using Travelling;

class Program
{
    static void Main()
    {
        // Створюємо нового мандрівника
        Traveler traveler = new Traveler("Maksim");
        traveler.SetLocation("Kyiv");

        // Додаємо міста до маршруту
        traveler.AddCity("lviv");
        traveler.AddCity("odessa");
        traveler.AddCity("dnipro");

        // Виводимо інформацію
        Console.WriteLine("--- Початковий стан ---");
        Console.WriteLine(traveler.ToString());

        // Тестуємо сортування
        Console.WriteLine("\n--- Сортуємо маршрут ---");
        traveler.SortRoute();
        Console.WriteLine(traveler.ToString());

        // Тестуємо клонування
        Console.WriteLine("\n--- Клонуємо мандрівника ---");
        Traveler clone = (Traveler)traveler.Clone();
        Console.WriteLine($"Клон рівний оригіналу? {traveler == clone}");
    }
}

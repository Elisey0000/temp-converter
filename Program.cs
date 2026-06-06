using System;
using System.Diagnostics;
using System.Reflection;
class TemperatureConverter{
static void Main()
{
    Console.WriteLine("Здравствуйте, Вы вошли в конвертер температур!");
    Thread.Sleep(500);
    Console.WriteLine("Какую единицу измерения хотите внести?\n1. Цельсий\n2. Фаренгейт\n3. Кельвин\nВведите номер");
    string? choice = Console.ReadLine();
    Console.Write("Введите температуру: ");
    double degree = Convert.ToDouble(Console.ReadLine());

    switch (choice)
    {
        case "1":
            ConvertFromCelsius(degree);
            break;
        case "2":
            ConvertFromFahrenheit(degree);
            break;
        case "3":
            ConvertFromKelvin(degree);
            break;
        default:
            Console.WriteLine($"Введите корректное значение единицы измерения, вы ввели {choice}, ожидалось: 1-3");
            break;
    }
}
static void ConvertFromCelsius(double c)
{
    double f = (c * 9 / 5) + 32;
    double k = c + 273.15;
    Console.WriteLine($"Фаренгейт: {f:F2}°F");
    Console.WriteLine($"Кельвин: {k:F2}К");
}

static void ConvertFromFahrenheit(double f)
{
    double c = (f - 32) * 5 / 9;
    double k = c + 273.15;
    Console.WriteLine($"Цельсий: {c:F2}°C");
    Console.WriteLine($"Кельвин: {k:F2}K");
}

static void ConvertFromKelvin(double k)
{
    double c = k - 273.15;
    double f = (c * 9 / 5) + 32;
    Console.WriteLine($"Цельсий: {c:F2}°C");
    Console.WriteLine($"Фаренгейт: {f:F2}°F");
}}

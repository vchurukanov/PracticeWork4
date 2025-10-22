using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1) Тестуємо метод генерації дійсних чисел
        Console.WriteLine("=== Тест 1: Генерація та обробка масиву дійсних чисел ===");
        ArrayUtils.GenerateAndProcessArray(10);

        // 2) Тестуємо метод лінійного пошуку
        Console.WriteLine("\n=== Тест 2: Лінійний пошук у заданому масиві ===");
        int[] testArr = { 4, 5, 2, 3, 8, 7, 6, 1 };
        ArrayUtils.FindMinMaxLinear(testArr);
    }
}

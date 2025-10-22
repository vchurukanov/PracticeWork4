using System;

public static class ArrayUtils
{
    // 1) Згенерувати масив випадкових дійсних чисел [0..1], відсортувати, знайти min/max
    public static void GenerateAndProcessArray(int size)
    {
        Random rand = new Random();
        double[] arr = new double[size];

        // Генеруємо масив випадкових чисел
        for (int i = 0; i < size; i++)
            arr[i] = rand.NextDouble();

        Console.WriteLine("Згенерований масив:");
        PrintArray(arr);

        // Сортуємо
        Array.Sort(arr);

        Console.WriteLine("\nВідсортований масив:");
        PrintArray(arr);

        double min = arr[0];
        double max = arr[^1]; // останній елемент

        Console.WriteLine($"\nМінімальний елемент: {min:F4}");
        Console.WriteLine($"Максимальний елемент: {max:F4}");
    }

    // 2) Лінійний пошук min/max у заданому масиві
    public static void FindMinMaxLinear(int[] arr)
    {
        int min = arr[0];
        int max = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min)
                min = arr[i];
            if (arr[i] > max)
                max = arr[i];
        }

        Console.WriteLine("\nМасив для пошуку:");
        PrintArray(arr);

        Console.WriteLine($"\nМінімальний елемент (лінійний пошук): {min}");
        Console.WriteLine($"Максимальний елемент (лінійний пошук): {max}");
    }

    // Допоміжний метод для виводу масиву
    private static void PrintArray<T>(T[] arr)
    {
        foreach (var item in arr)
            Console.Write($"{item} ");
        Console.WriteLine();
    }
}

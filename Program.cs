using System;
using System.Collections.Generic;

class KnapsackManualInput
{
    private static int[,] A;
    private static int[] w;
    private static int[] p;
    private static int k, W;

    static void Solve()
    {
        A = new int[k + 1, W + 1];

        // Заполнение нулевой строки
        for (int n = 0; n <= W; n++)
            A[0, n] = 0;

        // Основной цикл динамического программирования
        for (int s = 1; s <= k; s++)
        {
            for (int n = 0; n <= W; n++)
            {
                A[s, n] = A[s - 1, n];
                if (n >= w[s] && A[s - 1, n - w[s]] + p[s] > A[s, n])
                {
                    A[s, n] = A[s - 1, n - w[s]] + p[s];
                }
            }
        }
    }

    static void PrintResults()
    {
        
        Console.WriteLine($"Максимальная стоимость: {A[k, W]}");

        if (A[k, W] == 0)
        {
            Console.WriteLine("Не удалось уложить ни одного предмета.");
            return;
        }

        List<int> items = GetSelectedItems();

        Console.WriteLine("\nВыбранные предметы:");
        int totalWeight = 0;
        foreach (int item in items)
        {
            Console.WriteLine($"  Предмет {item}: вес = {w[item]}, стоимость = {p[item]}");
            totalWeight += w[item];
        }

        Console.WriteLine($"\nОбщий вес: {totalWeight} кг");
        Console.WriteLine($"Общая стоимость: {A[k, W]}");
        Console.WriteLine($"Неиспользованная вместимость: {W - totalWeight} кг");

        PrintTable();
        
    }
    static List<int> GetSelectedItems()
    {
        List<int> result = new List<int>();
        int s = k;
        int n = W;

        while (s > 0 && n > 0)
        {
            if (A[s, n] == A[s - 1, n])
            {
                s--;
            }
            else
            {
                result.Add(s);
                n -= w[s];
                s--;
            }
        }

        result.Reverse();
        return result;
    }

    static void PrintTable()
    {
        Console.WriteLine("\nТаблица решений A[s][n]:");
        Console.Write("s\\n |");
        for (int n = 0; n <= W; n++)
            Console.Write($"{n,4}");
        Console.WriteLine("\n" + new string('-', (W + 1) * 4 + 5));

        for (int s = 0; s <= k; s++)
        {
            Console.Write($"{s,2}  |");
            for (int n = 0; n <= W; n++)
            {
                Console.Write($"{A[s, n],4}");
            }
            Console.WriteLine();
        }
    }
    static void Main()
    {
        Console.WriteLine("Задача о рюкзаке\n");


        Console.Write("Введите количество предметов (k): ");
        k = int.Parse(Console.ReadLine());

        Console.Write("Введите вместимость рюкзака (W): ");
        W = int.Parse(Console.ReadLine());

        // Инициализация массивов (индексация с 1 для удобства)
        w = new int[k + 1];
        p = new int[k + 1];

        Console.WriteLine("\nВведите данные о предметах:");
        Console.WriteLine("Формат: вес стоимость");

        for (int i = 1; i <= k; i++)
        {
            Console.Write($"Предмет {i}: ");
            string[] input = Console.ReadLine().Split();

            
            while (input.Length < 2 || !int.TryParse(input[0], out w[i]) || w[i] <= 0 || !int.TryParse(input[1], out p[i]) || p[i] <= 0)
            {
                Console.Write($"Ошибка! Введите вес и стоимость (положительные целые числа): ");
                input = Console.ReadLine().Split();
            }
        }

        // Решение задачи
        Solve();

        // Вывод результатов
        PrintResults();
    }



}
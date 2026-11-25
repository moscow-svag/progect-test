using System;
using System.Collections.Generic;
using System.IO;
public class MainClass
{
    public static void Main()
    {
        string Name = Console.ReadLine()!;
        string[] task = new string[]
        {
            "Сколько будет 2+2*2?",
            "Бревно нужно распилить на 10 частей. Сколько распилов надо сделать?",
            "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
            "Укол делают каждые полчаса. Сколько нужно минут для трёх уколов?",
            "5 свечей горело, 2 потухли. Сколько свечей осталось?"
        };
        int[] correct = new int[] { 6, 9, 25, 60, 2 };
        int[] order = ShuffleIndices(task.Length);
        int count = 0;
        while (true)
        {
            order = ShuffleIndices(task.Length);
            count = 0;

            for (int i = 0; i < order.Length; i++)
            {
                int index = order[i];
                Console.WriteLine($"Вопрос №{i + 1}");
                Console.WriteLine(task[index]);

                int otvet = GetAnswerAndCheck();

                if (otvet == correct[index])
                {
                    count++;
                    Console.WriteLine("Верно!");
                }
                else
                {
                    Console.WriteLine($"Неверно. Правильный ответ: {correct[index]}");
                }

                Console.WriteLine();
            }

            string diagnosis = GetDiagnosis(count);

            Console.WriteLine($"{Name}, {diagnosis}");

            File.AppendAllText("results.txt", $"{Name};{count};{diagnosis}{Environment.NewLine}");

            Console.WriteLine("Не хотите ли пройти тест еще раз?");
            string otvet2 = Console.ReadLine()!;

            if (otvet2 == "НЕТ")
            {
                break;
            }
            else if (otvet2 == "ДА")
            {
                continue;
            }
        }
        Console.WriteLine("Показать все результаты? ДА/НЕТ");

        string answer = Console.ReadLine()!;

        if (answer == "ДА")
        {
            ShowResults();
        }
    }
    static string GetDiagnosis(int count)
    {
        switch (count)
        {
            case >= 5: return "Вы гений";
            case 4: return "Вы талантливый";
            case 3: return "Вы нормальный";
            case 2: return "Вы особенный";
            case 1: return "Главное здоровье";
            default: return "Ничего не поможет";
        }
    }
    static int[] ShuffleIndices(int n)
    {
        int[] indices = new int[n];
        for (int i = 0; i < n; i++)
            indices[i] = i;
        Random random = new Random();
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            int temp = indices[i];
            indices[i] = indices[j];
            indices[j] = temp;
        }
        return indices;
    }
    static int GetAnswerAndCheck()
    {
        while (true)
        {
            string otvet = Console.ReadLine()!;
            if (int.TryParse(otvet, out int peremen))
                return peremen;
            Console.WriteLine("Неверный формат входных данных");
        }
    }
    static void ShowResults()
    {
        if (!File.Exists("results.txt"))
        {
            Console.WriteLine("Результатов пока нет.");
            return;
        }

        string[] results = File.ReadAllLines("results.txt");

        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine("{0,-20} {1,-20} {2}", "ФИО", "Кол-во правильных ответов", "Диагноз");
        Console.WriteLine("-----------------------------------------------");

        for (int i = 0; i < results.Length; i++)
        {
            string[] data = results[i].Split(';');

            Console.WriteLine("{0,-20} {1,-20} {2}", data[0], data[1], data[2]);
        }

        Console.WriteLine("-----------------------------------------------");
    }
}

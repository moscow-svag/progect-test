using System;
using System.Collections.Generic;

public class MainClass
{
    public static void Main()
    {
        string Name = Console.ReadLine();
        string[] task = new string[]
        {
            "Сколько будет 2+2*2?",
            "Бревно нужно распилить на 10 частей. Сколько распилов надо сделать?",
            "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
            "Укол делают каждые полчаса. Сколько нужно минут для трёх уколов?",
            "5 свечей горело, 2 потухли. Сколько свечей осталось?"
        };
        int[] correct = new int[] { 6, 9, 25, 60, 5 };
        int[] order = ShuffleIndices(task.Length);
        int repitCount = 0;
        int count = 0;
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
        switch (count)
        {
            case 5: Console.WriteLine($"{Name}, вы гений"); break;
            case 4: Console.WriteLine($"{Name}, вы талантливый"); break;
            case 3: Console.WriteLine($"{Name}, вы нормальный"); break;
            case 2: Console.WriteLine($"{Name}, вы особенный"); break;
            case 1: Console.WriteLine($"{Name}, главное здоровье"); break;
            default: Console.WriteLine($"{Name}, ничего не поможет"); break;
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
            string otvet = Console.ReadLine();
            if (int.TryParse(otvet, out int peremen))
                return peremen;
            Console.WriteLine("Неверный формат входных данных");
        }
    }
}

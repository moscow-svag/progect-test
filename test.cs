using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
public class MainClass
{
    public static void Main()
    {
        Console.WriteLine("введите имя");
        string Name = Console.ReadLine()!;
        List<string> task = [
        
            "Сколько будет 2+2*2?",
            "Бревно нужно распилить на 10 частей. Сколько распилов надо сделать?",
            "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
            "Укол делают каждые полчаса. Сколько нужно минут для трёх уколов?",
            "5 свечей горело, 2 потухли. Сколько свечей осталось?","Продолжите последовательность: 1, 1, 2, 3, 5, 8, ?",
            "Одно яйцо варят 4 минуты. Сколько минут надо варить 6 яиц?","Сколько концов у двух с половиной палок?",
            "У отца Мэри есть пять дочерей: Елизаветта,Артурчик, Камилла, Августина. Как зовут пятую дочь? (Ответ — количество букв в имени пятой дочери)"
        ];
        int tsk = task.Count;

        List<int> correct =  [6, 9, 25, 60, 2 ,13,4,6,4];
        int[] order = ShuffleIndices(task.Count);
        int count = 0;
        while (true)
        {
            order = ShuffleIndices(task.Count);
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

            string diagnosis = GetDiagnosis(count, tsk);

            Console.WriteLine($"{Name}, {diagnosis}");

            File.AppendAllText("results.txt", $"{Name};{count};{diagnosis}{Environment.NewLine}");

            Console.WriteLine("Не хотите ли пройти тест еще раз?");
            string otvet2 = Console.ReadLine()!;
            bool otvet3 = Yesorno(otvet2);
            if (otvet3 == false)
            {
                break;
            }
            else if (otvet3)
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
        Console.WriteLine("не хотете ли добавить совй вотпос ?  ДА/НЕТ");
        string otvetSoglas = Console.ReadLine()!;
        if (otvetSoglas == "ДА")
        {
            
        }
        
    }
    static string GetDiagnosis(int count, int questionsCount)
    {

        double percent = questionsCount == 0 ? 0 : (double)count / questionsCount * 100.0;

        if (percent >= 90) return "гений";
        if (percent >= 70) return "талантливый";
        if (percent >= 50) return "нормальный";
        if (percent >= 30) return "особенный (ДЕБИЛ)";
        if (percent >= 10) return "главное здоровье(хуже дебила)";
        return "Ничего не поможет";
    }
    static int[] ShuffleIndices(int n)
    {
        int[] indices = new int[n];
        for (int i = 0; i < n; i++)
            indices[i] = i;
        Random random = new Random();
        for (int i = 0; i < n - 1; i++)
        {
            int j = random.Next(i, n);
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
    static bool Yesorno(string Otvet)
    {
        if (Otvet == "ДА")
            return true;
        else  
            { return false; }
    }
}

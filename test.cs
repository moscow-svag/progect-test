using System;
using System.Collections.Generic;
using System.IO;

public class MainClass
{
    public static void Main()
    {
        Console.WriteLine("введите имя");
        string name = Console.ReadLine()!;

        if (!File.Exists("qustions.txt"))
        {
            File.WriteAllText("qustions.txt", "");
        }

        string[] questions = File.ReadAllLines("qustions.txt");
        List<string> tasks = GetQuestions(questions);
        List<int> corrects = GetAnswers(questions);

        int tsk = tasks.Count;
        int[] tasksOrder = ShuffleIndices(tasks.Count);
        int correctAnswersCount = 0;

        if (tasks.Count == 0)
        {
            Console.WriteLine("Вопросов пока нет!");
        }
        else
        {
            while (true)
            {
                tasksOrder = ShuffleIndices(tasks.Count);
                correctAnswersCount = 0;

                for (int i = 0; i < tasksOrder.Length; i++)
                {
                    int index = tasksOrder[i];
                    Console.WriteLine($"Вопрос №{i + 1}");
                    Console.WriteLine(tasks[index]);

                    int answer = ReadInt();

                    if (answer == corrects[index])
                    {
                        correctAnswersCount++;
                        Console.WriteLine("Верно!");
                    }
                    else
                    {
                        Console.WriteLine($"Неверно. Правильный ответ: {corrects[index]}");
                    }

                    Console.WriteLine();
                }

                string diagnosis = GetDiagnosis(correctAnswersCount, tsk);

                Console.WriteLine($"{name}, {diagnosis}");

                File.AppendAllText("results.txt",
                    $"{name};{correctAnswersCount};{diagnosis}{Environment.NewLine}");

                if (!YesOrNo("Не хотите ли пройти тест еще раз? ДА/НЕТ"))
                {
                    break;
                }
            }
        }

        if (YesOrNo("Показать все результаты? ДА/НЕТ"))
        {
            ShowResults();
        }

        if (YesOrNo("Не хотите ли добавить свой вопрос? ДА/НЕТ"))
        {
            Console.WriteLine("Введите свой вопрос:");
            string yourQuestion = Console.ReadLine()!;

            Console.WriteLine("Введите ответ:");
            int yourAnswer = ReadInt();

            File.AppendAllText("qustions.txt",
                $"{yourQuestion};{yourAnswer}{Environment.NewLine}");

            Console.WriteLine("Вопрос добавлен!");
        }

        if (YesOrNo("Хотите удалить вопрос? ДА/НЕТ"))
        {
            List<string> questionsList = new List<string>(
                File.ReadAllLines("qustions.txt"));

            if (questionsList.Count == 0)
            {
                Console.WriteLine("Вопросов для удаления нет!");
            }
            else
            {
                for (int i = 0; i < questionsList.Count; i++)
                {
                    string[] parts = questionsList[i].Split(';');
                    Console.WriteLine($"{i + 1}. {parts[0]}");
                }

                Console.WriteLine("Введите номер вопроса, который хотите удалить:");
                int number = ReadInt();

                if (number >= 1 && number <= questionsList.Count)
                {
                    questionsList.RemoveAt(number - 1);

                    File.WriteAllLines("qustions.txt", questionsList);

                    Console.WriteLine("Вопрос удалён!");
                }
                else
                {
                    Console.WriteLine("Такого вопроса нет!");
                }
            }
        }
    }

    static string GetDiagnosis(int count, int questionsCount)
    {
        double percent = questionsCount == 0 ? 0 : (double)count / questionsCount * 100.0;

        if (percent >= 90) return "гений";
        if (percent >= 70) return "талантливый";
        if (percent >= 50) return "нормальный";
        if (percent >= 30) return "особенный (ДЕБИЛ)";
        if (percent
            >= 10) return "главное здоровье(хуже дебила)";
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

    static void ShowResults()
    {
        if (!File.Exists("results.txt"))
        {
            Console.WriteLine("Результатов пока нет.");
            return;
        }

        string[] results = File.ReadAllLines("results.txt");

        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine("{0,-20} {1,-20} {2}",
            "ФИО", "Кол-во правильных ответов", "Диагноз");
        Console.WriteLine("-----------------------------------------------");

        for (int i = 0; i < results.Length; i++)
        {
            string[] data = results[i].Split(';');

            Console.WriteLine("{0,-20} {1,-20} {2}",
                data[0], data[1], data[2]);
        }

        Console.WriteLine("-----------------------------------------------");
    }

    static bool YesOrNo(string question)
    {
        Console.WriteLine(question);
        string answer = Console.ReadLine()!;
        return answer.ToUpper() == "ДА";
    }

    static int ReadInt()
    {
        while (true)
        {
            string answer = Console.ReadLine()!;

            if (int.TryParse(answer, out int number))
                return number;

            Console.WriteLine("Неверный формат входных данных. Введите число:");
        }
    }

    static List<string> GetQuestions(string[] questionsWithAnswers)
    {
        List<string> questions = [];

        for (int i = 0; i < questionsWithAnswers.Length; i++)
        {
            string[] questionWithAnswer = questionsWithAnswers[i].Split(';');
            questions.Add(questionWithAnswer[0]);
        }

        return questions;
    }

    static List<int> GetAnswers(string[] questionsWithAnswers)
    {
        List<int> answers = [];

        for (int i = 0; i < questionsWithAnswers.Length; i++)
        {
            string[] questionWithAnswer = questionsWithAnswers[i].Split(';');
            answers.Add(Convert.ToInt32(questionWithAnswer[1]));
        }

        return answers;
    }
} вот код
            

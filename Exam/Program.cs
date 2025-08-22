using System;
using System.Collections.Generic;
namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Subject ID:");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Subject Name:");
            string name = Console.ReadLine();

            Subject subject = new Subject(id, name);

            Console.WriteLine("Enter Exam Time (minutes):");
            int time = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Number of Questions:");
            int numQ = int.Parse(Console.ReadLine());

            Console.WriteLine("Choose Exam Type (1 = Final, 2 = Practical):");
            int examType = int.Parse(Console.ReadLine());

            Exam exam;
            if (examType == 1)
                exam = new FinalExam(time, numQ);
            else
                exam = new PracticalExam(time, numQ);

            for (int i = 0; i < numQ; i++)
            {
                Console.WriteLine($"Enter Header for Question {i + 1}:");
                string header = Console.ReadLine();
                Console.WriteLine("Enter Body of Question:");
                string body = Console.ReadLine();
                Console.WriteLine("Enter Mark:");
                int mark = int.Parse(Console.ReadLine());

                Console.WriteLine("Choose Question Type (1 = True/False, 2 = MCQ):");
                int qType = int.Parse(Console.ReadLine());

                Question q;
                if (qType == 1)
                {
                    q = new TrueFalseQuestion(header, body, mark);
                    Console.WriteLine("Enter Correct Answer (1 = True, 2 = False):");
                    int right = int.Parse(Console.ReadLine());
                    q.RightAnswer = q.Answers[right - 1];
                }
                else
                {
                    Console.WriteLine("Enter number of choices:");
                    int choices = int.Parse(Console.ReadLine());
                    Answer[] answers = new Answer[choices];
                    for (int j = 0; j < choices; j++)
                    {
                        Console.WriteLine($"Enter text for answer {j + 1}:");
                        string ansText = Console.ReadLine();
                        answers[j] = new Answer(j + 1, ansText);
                    }
                    q = new MCQQuestion(header, body, mark, answers);
                    Console.WriteLine("Enter Correct Answer ID:");
                    int right = int.Parse(Console.ReadLine());
                    q.RightAnswer = answers[right - 1];
                }

                exam.Questions.Add(q);
            }

            subject.CreateExam(exam);
            Console.WriteLine("\n--- Exam Created Successfully ---\n");
            subject.SubjectExam.ShowExam();
        }
    }
}

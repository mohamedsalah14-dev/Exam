using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== Final Exam ===");
            int totalMark = 0;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}");
                totalMark += q.Mark;
                Console.WriteLine("----------------------");
            }
            Console.WriteLine($"Total Grade: {totalMark}");
        }
    }
}

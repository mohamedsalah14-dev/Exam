using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answers)
            : base(header, body, mark)
        {
            Answers = answers;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header} - {Body}  (Mark: {Mark})");
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }
}

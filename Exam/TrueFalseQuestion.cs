using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark)
       : base(header, body, mark)
        {
            Answers = new Answer[2];
            Answers[0] = new Answer(1, "True");
            Answers[1] = new Answer(2, "False");
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header} - {Body}  (Mark: {Mark})");
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }

    }
}

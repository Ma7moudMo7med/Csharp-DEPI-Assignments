using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.Complete;

namespace C_Project.Exam
{
    internal class FinalExam<T> : Exam<T> where T : Question,ICloneable
    {
        public FinalExam(TimeSpan _Time, Subject _Subject, string _logFile) : base(_Time, _Subject, _logFile) { }

        public FinalExam(TimeSpan _Time, Subject _Subject, QuestionList<T> questions) : base(_Time, _Subject, questions) { }

        public override void ShowExam()
        {
            Console.WriteLine("Final Exam:");
            foreach (var q in Questions)
            {
                TakeAnswer(q);
                Console.WriteLine();
            }

        }
    }
}

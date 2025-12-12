using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.Complete;
using C_Project.questions;

namespace C_Project.Exam
{
    internal class PracticeExam<T> : Exam<T> where T : Question,ICloneable
    {
        public PracticeExam(TimeSpan _Time, Subject _Subject, String _logFile) : base(_Time, _Subject, _logFile) { }

        public PracticeExam(TimeSpan _Time, Subject _Subject, QuestionList<T> questions) : base(_Time, _Subject, questions) { }

        public override void ShowExam()
        {
            Console.WriteLine("Practice Exam:");
            foreach (var q in Questions)
            {
                TakeAnswer(q);
                Console.WriteLine();
            }
            Console.WriteLine("\n==== Exam Finished ====");
            Console.WriteLine("Correct Answers:\n");
            ShowAnswer();
        }
        public void ShowAnswer()
        {
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                var correctAnswers = q.Answers.GetAllCorrectAnswer();

                foreach (var ans in correctAnswers)
                {
                    Console.WriteLine($"- {ans.Text}");
                }
                Console.WriteLine();
            }
        }

    }
}

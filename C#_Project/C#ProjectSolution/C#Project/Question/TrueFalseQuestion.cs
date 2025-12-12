using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project.Complete
{
    internal class TrueFalseQuestion : Question
    {

        public TrueFalseQuestion(string _Header, string _Body, int _Marks, bool _CorrectAnswer) : base(_Header, _Body, _Marks)
        {
            Answers.AddAnswer("True", _CorrectAnswer = true);
            Answers.AddAnswer("False", _CorrectAnswer = false);
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(this);
            Answers.ShowAnswers();

        }
        public override object Clone() // => new TrueFalseQuestion(Header, Body, Marks, Answers.First(a => a.Text == "True").IsCorrect);
        {
            var copy = (TrueFalseQuestion)base.Clone();
            return copy;
        }

    }
}

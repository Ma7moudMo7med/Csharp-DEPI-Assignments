using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.questions;

namespace C_Project.Complete
{
    internal class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string _Header, string _Body, int _Marks /*AnswerList answers*/) : base(_Header, _Body, _Marks)

        {
            //foreach (Answer answer in answers)
            //    Answers.Add(answer);
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(this);
            Console.WriteLine("Choose One Answer:");
            Answers.ShowAnswers();
        }

        public override object Clone() 
        {
            var copy = (ChooseOneQuestion)base.Clone();
            return copy;
        }
    }
}

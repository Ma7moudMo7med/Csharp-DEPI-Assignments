using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.questions;

namespace C_Project.Complete
{
    internal class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string _Header, string _Body, int _Marks/*, AnswerList answers*/) : base(_Header, _Body, _Marks)
        {
            //foreach (Answer answer in answers)
            //    Answers.Add(answer);
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(this);
            Console.WriteLine("Choose All Possible Answer:");
            Answers.ShowAnswers();
        }

        public override object Clone()
        {
            var copy = (ChooseAllQuestion)base.Clone();
            return copy;
        }
    }
}

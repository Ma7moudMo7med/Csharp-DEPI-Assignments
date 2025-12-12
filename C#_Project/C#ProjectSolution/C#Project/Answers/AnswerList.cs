using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project.questions
{
    internal class AnswerList : List<Answer>, ICloneable
    {
        public AnswerList() : base() { }
        public AnswerList(IEnumerable<Answer> list) : base(list) { }

        public void AddAnswer(string text, bool isCorrect = false)
        {
            this.Add(new Answer(text, isCorrect));
        }

        public void ShowAnswers()
        {
            int index = 1;
            foreach (var answer in this)
            {
                Console.WriteLine($"{index}. {answer.Text}");
                index++;
            }


        }

        public List<Answer> GetAllCorrectAnswer()
        {
            return this.Where(a => a.IsCorrect).ToList();
        }

        public Answer GetCorrectAnswer()
        {
            return this.FirstOrDefault(a => a.IsCorrect);
        }

        public object Clone()
        {
            var ClonList = new AnswerList();
            this.ForEach(a => ClonList.Add((Answer)a.Clone()));
            return ClonList;
        }
    }
}

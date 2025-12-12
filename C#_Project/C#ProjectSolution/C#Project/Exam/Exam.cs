using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.Complete;
using C_Project.questions;

namespace C_Project.Exam
{
    internal abstract class Exam<T>  : ICloneable, IComparable<Exam<T>> where T : Question, ICloneable
    {
        public TimeSpan Time { get; set; }
        public int NumberOfQuestions => Questions.Count;
        public Subject Subject { get; set; }
        public QuestionList<T> Questions { get; set; }
        public Dictionary<Question, AnswerList> QuestionAnswerMap { get; set; }
        public Exam(TimeSpan _Time, Subject _Subject, string _logFilePath) : this(_Time, _Subject, new QuestionList<T>(_logFilePath)) { }

        public Exam(TimeSpan _Time, Subject _Subject, QuestionList<T> question)
        {
            Time = _Time;
            Subject = _Subject;
            Questions = question;
            QuestionAnswerMap = new Dictionary<Question, AnswerList>();
        }

        public abstract void ShowExam();

        public override string ToString() =>
            $"Exam on {Subject?.Name} | Duration: {Time} | Questions: {NumberOfQuestions}";

        public override int GetHashCode() => 
            HashCode.Combine(Time, Subject,NumberOfQuestions);

        public override bool Equals(object? obj)
        {
            if (obj is Exam<T> other)
            {
                return Time == other.Time &&
                    (Subject?.Equals(other.Subject) ??other.Subject == null)
                    && this.NumberOfQuestions == other.NumberOfQuestions;
            }
            return false;
        }
        public int CompareTo(Exam<T>? other)
        {
            if (other == null) return 1;
            int result = Time.CompareTo(other.Time);
            if (result == 0)
                result = NumberOfQuestions.CompareTo(other.NumberOfQuestions);
            return result;
        }

        public object Clone()
        {
            var clone = (Exam<T>)this.MemberwiseClone();
            clone.Questions = (QuestionList<T>)this.Questions.Clone();
            clone.QuestionAnswerMap = new Dictionary<Question, AnswerList>();
            foreach (var item in this.QuestionAnswerMap)
                clone.QuestionAnswerMap.Add((Question)item.Key.Clone(), (AnswerList)item.Value.Clone());
            return clone;
        }

        public virtual void TakeAnswer(Question q)
        {
            q.ShowQuestion();
            if (q is ChooseAllQuestion)
            {
                Console.WriteLine("Enter your answers (e.g. 1,2,3): ");
                bool valid = false;
                while (!valid)
                {
                    string? input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Please enter at least one number!");
                        continue;
                    }
                    var parts = input.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    List<int> selectedChoices = new List<int>();
                    bool allValid = true;
                    foreach (var part in parts)
                    {
                        if (int.TryParse(part, out int choice) && choice > 0 && choice <= q.Answers.Count)
                        {
                            selectedChoices.Add(choice);
                        }
                        else
                        {
                            allValid = false;
                            break;
                        }
                    }

                    if (allValid)
                    {
                        valid = true;
                        AnswerList chosen = new AnswerList();
                        foreach (var index in selectedChoices)
                        {
                            q.Answers[index - 1].IsSelected = true;
                            chosen.Add(q.Answers[index - 1]);
                        }
                        QuestionAnswerMap[q] = chosen;
                    }
                    else
                    {
                        Console.WriteLine("❌ Invalid input, try again.");
                    }
                }
            }
            else
            {
                // اختيار واحد
                Console.WriteLine("Enter your answer (number): ");
                bool valid = false;
                while (!valid)
                {
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out int choice) && choice > 0 && choice <= q.Answers.Count)
                    {
                        valid = true;
                        q.Answers[choice - 1].IsSelected = true;
                        QuestionAnswerMap[q] = new AnswerList { q.Answers[choice - 1] };
                    }
                    else
                    {
                        Console.WriteLine("❌ Invalid input, please enter a valid number.");
                    }
                }
            }
        }
    }
}

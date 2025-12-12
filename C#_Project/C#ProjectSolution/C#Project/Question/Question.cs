using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Project.questions;

namespace C_Project.Complete
{
    internal abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }

        public AnswerList Answers { get; set; } = new AnswerList();

        public Question(string _Header, string _Body, int _Marks)
        {
            Header = _Header;
            Body = _Body;
            Marks = _Marks;
            
        }

        public abstract void ShowQuestion();

        public override string ToString()
        {
            return $"{Header}: {Body} ({Marks} Marks) ";
        }

       

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return Marks.CompareTo(other.Marks);
        }

        public override bool Equals(object obj)
        {
            if (obj is Question q)
            {
                return Header == q.Header &&
                    Body == q.Body &&
                    Marks == q.Marks;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Header, Body, Marks);

        public virtual object Clone()
        {
            var cloned = (Question)this.MemberwiseClone();
            cloned.Answers = (AnswerList)this.Answers.Clone();
            return cloned;
        }
    }
}

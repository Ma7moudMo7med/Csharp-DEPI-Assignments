using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project.questions
{
    internal class Answer : ICloneable, IComparable<Answer>
    {
        public string Text { get; set; }

        public bool IsCorrect { get; set; }

        public bool IsSelected { get; set; }

        public Answer(string _Text, bool _IsCorrect = false)
        {
            Text = _Text;
            IsCorrect = _IsCorrect;
            IsSelected = false;
        }

        public override string ToString() => Text;
        public override bool Equals(object obj)
        {
            if (obj is Answer other)
            {
                return this.Text == other.Text
                   && this.IsCorrect == other.IsCorrect;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Text, IsCorrect);

        public object Clone() => this.MemberwiseClone();

        public int CompareTo(Answer other)
        {
            if (this.Equals(other)) return 0;
            if (other == null || (!this.IsCorrect && other.IsCorrect))
                return 1;
            if (this.IsCorrect && !other.IsCorrect)
                return -1;
            return string.Compare(Text, other.Text);

        }
    }
}

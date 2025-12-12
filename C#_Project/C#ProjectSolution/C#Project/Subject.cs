using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project
{
    internal class Subject
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public List<Student> Students { get; set; }

        public Subject(int _Code, string _Name)
        {
            Code = _Code;
            Name = _Name;
            Students = new List<Student>();
        }

        public override string ToString() => $"Subject Name: {Name}, Code: {Code}";

    }
}

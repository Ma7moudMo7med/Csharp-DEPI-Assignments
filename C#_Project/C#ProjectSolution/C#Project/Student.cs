using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Project
{
    internal class Student
    {
        public int StuId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public Student(int _StuId, string _Name, string _Email, string _PhoneNumber, string _Address)
        {
            StuId = _StuId;
            Name = _Name;
            Email = _Email;
            PhoneNumber = _PhoneNumber;
            Address = _Address;
        }

        public override string ToString()
        {
            return $"Id is {StuId}, Name is {Name}, Email is {Email}, PhoneNumber is {PhoneNumber}, Address is {Address}";
        }



    }
}

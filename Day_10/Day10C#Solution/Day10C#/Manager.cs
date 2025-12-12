using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10C_
{
    internal class Manager : Employee
    {
        public Manager(int id, string name, decimal salary) : base(id, name, salary)
        {
        }
        public override int CompareTo(Employee other)
        {
           return other.Salary.CompareTo(Salary);

        }
    }
}

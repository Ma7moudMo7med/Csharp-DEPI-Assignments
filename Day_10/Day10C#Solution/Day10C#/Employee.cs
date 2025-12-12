using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10C_
{
    internal class Employee : IComparable<Employee>, ICloneable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public Employee(int id, string name, decimal salary )
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public virtual int CompareTo(Employee other)
        {
            if (this.Salary > other.Salary)
                return 1;
            else if (this.Salary < other.Salary)
                return -1;
            else return 0;  
        }
        public object Clone()
        {
            return new Employee(Id, Name, Salary);
        }

        public override string ToString()
        {
            return $"Id is :{Id}, Name is {Name}, Salary is {Salary}";
        }
    }
}

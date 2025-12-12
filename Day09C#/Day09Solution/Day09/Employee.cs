using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09
{
    internal class Employee : IComparable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }

        public Department department { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Salary: {Salary}, Department: {department}" ;
        }

        public override bool Equals(object obj)
        {
           Employee employee = (Employee)obj ;
             // return (this.Id == employee.Id && this.Name == employee.Name && this.Salary == employee.Salary );
            //return employee.Salary == Salary ; // using during use RepleaceArr() Gernerkic Method
            // return employee.Id == Id; // using during use RepleaceArr()  Gernerkic method
            // return employee.Name == Name; // using during use RepleaceArr() Gernerkic method
           return (this.department.DeptId == employee.department.DeptId && this.department.DeptName == employee.department.DeptName);
        }

        public int CompareTo(object obj)
        {
           Employee other = (Employee)obj ;
            if (this.Salary > other.Salary)
            {
                return 1;
            }
            if(this.Salary < other.Salary)
            { 
                return -1; 
            }
            return 0;
        }
    }
}

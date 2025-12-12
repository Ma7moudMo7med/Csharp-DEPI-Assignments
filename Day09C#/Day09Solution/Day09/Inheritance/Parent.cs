using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09.Inheritance
{
    internal class Parent
    {
        public virtual void Show()
        {
            Console.WriteLine("I am Parent class method");
        }
        private int salary;

        public virtual int Salary
        {
            get { return salary; }
            set { salary = value + 1000 ; }
        }
        public virtual void DisplaySalary()
        {
            Console.WriteLine("Salary: " + Salary);
        }
    }
    class Child : Parent
    {
        public override void Show()
        {
            Console.WriteLine("I am Child class method");
        }
        private int salary;
        public sealed override int Salary
        {
            get { return salary; }
            set { salary = value + 2000; }
        }
        public override void DisplaySalary()
        {
            Console.WriteLine("Salary: " + Salary) ;
        }

    }
}


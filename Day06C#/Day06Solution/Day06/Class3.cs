using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day06
{
    internal class Employee
    {
        private int empId;
        private string empName;
        private decimal salary;
        public Employee()
        {
            empId = 0;
            empName = "Unknown";
            salary = 0.0m;
        }
        public Employee(int _id, string _name, decimal _salary)
        {
            empId = _id;
            empName = _name;
            Salary = _salary;
        }

        public int EmpId
        {
            get { return empId; }
            set { empId = value; }
        }

        public void SetName(string name)
        {
            empName = name;
        }
        public string GetName()
        {
            return empName;
        }
        //public string EmpName
        //{ 
        //    get { return empName; }
        //    set { empName = value; }
        //}
        public decimal Salary
        {
            get { return salary; }
            set { salary = value; }
        }
        override public string ToString()
        {
            return $"Employee ID: {empId}, Name: {empName}, Salary: {salary:C}";
        }
    }
}

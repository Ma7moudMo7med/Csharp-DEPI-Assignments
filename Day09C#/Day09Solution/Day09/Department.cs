using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09
{
    internal class Department 
    {
        public string DeptName { get; set; }
        public int DeptId { get; set; }

        public override bool Equals(object obj)
        {
            Department department = (Department)obj;
            return (this.DeptId == department.DeptId && this.DeptName == department.DeptName);
        }

        public override string ToString()
        {
           return $"DeptId: {DeptId}, DeptName: {DeptName}";
        }


    }
}

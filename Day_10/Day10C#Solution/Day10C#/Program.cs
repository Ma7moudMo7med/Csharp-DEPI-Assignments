using System;
using System.Collections.Generic;
using System.Linq;

namespace Day10C_
{
    internal class Program
    {
        class SortingAlgorithm<T> where T : IComparable<T>
        {
            public static void Sort(T[] items)
            {
                for (int i = 0; i < items.Length - 1; i++)
                {
                    for (int j = 0; j < items.Length - 1 - i; j++)
                    {
                        if (items[j].CompareTo(items[j + 1]) == 1)
                        {
                            Swap(ref items[j], ref items[j + 1]);
                        }
                    }
                }
            }
            public static void Swap(ref T x, ref T y)
            {
                T temp = x;
                x = y;
                y = temp;
            }
        }
        class SortingTwo<T> where T : ICloneable
        {
            public static void Sort(T[] items, Func<T, T, bool> sort)
            {
                for (int i = 0; i < items.Length - 1; i++)
                {
                    for (int j = 0; j < items.Length - 1 - i; j++)
                    {
                        if (sort(items[j], items[j + 1]))
                        {
                            Swap(ref items[j], ref items[j + 1]);
                        }

                    }
                }

            }
            public static void Swap(ref T x, ref T y)
            {
                T temp = x;
                x = y;
                y = temp;
            }
            public static T GetDefult()
            {
                return default(T);
            }
        }
        #region Problem11
        public delegate string StringTransformer(string s);
        public static List<string> ApplyTransformation(List<string> items, StringTransformer transformer)
        {
            List<string> result = new List<string>();
            foreach (string s in items)
                result.Add(transformer(s));
            return result;
        }
        #endregion
        #region Problem12
        public delegate int Operations(int a, int b);
        public static int ApplyOperations(int a, int b, Operations operation)
        {
            return operation(a, b);
        } 
        #endregion



        static void Main(string[] args)
        {
            #region Problem01
            //Employee emp1 = new Employee(1, "Ali", 5000);
            //Employee emp2 = new Employee(2, "Ahmed", 2560000);
            //Employee emp3 = new Employee(3, "khalid", 505255);
            //Employee[] employees = { emp1, emp2, emp3 };
            //SortingAlgorithm<Employee>.Sort(employees);
            //foreach (Employee emp in employees)
            //{
            //    Console.WriteLine(emp.ToString());
            //} 
            #endregion
            #region Problem02
            //int[] arr = { 1, 2, 3, 4, 8,5,9,7 };
            //SortingTwo<int>.Sort(arr, (x, y) => x < y);
            //foreach (int num in arr)
            //{
            //    Console.WriteLine(num);
            //} 
            #endregion
            #region Problem03
            //string[] arr = { "ali", "Ahmed", "mona", "Rawan", "Khalid" };

            //SortingTwo<string>.Sort(arr, (x, y) => x?.Length > y?.Length);
            //foreach (string s in arr)
            //    Console.WriteLine(s); 
            #endregion
            #region Problem04
            //Manager emp1 = new Manager(1, "Ali", 5000);
            //Manager emp2 = new Manager(2, "Ahmed", 2560000);
            //Manager emp3 = new Manager(3, "khalid", 505255);
            //Manager[] managers = { emp1, emp2, emp3 };
            //SortingTwo<Manager>.Sort(managers,(x,y) => x.CompareTo(y) < 0 );
            //foreach (Manager m in managers)
            //    Console.WriteLine(m); 
            #endregion
            #region Problem05
            //Employee emp1 = new Employee(1, "mona", 5000);
            //Employee emp2 = new Employee(2, "ali", 2560000);
            //Employee emp3 = new Employee(3, "ahmed", 505255);
            //Employee[] employees = { emp1, emp2, emp3 };
            //Func<Employee,Employee,bool> CompareFunc = 
            //    (e1,e2) => e1?.Name.Length > e2?.Name.Length;
            //SortingTwo<Employee>.Sort(employees, CompareFunc);
            //foreach (Employee emp in employees)
            //    Console.WriteLine(emp); 
            #endregion
            #region Problem06
            //int[] arr = { 1, 2, 3, 4, 5, 9, 8, 7, 12 };
            //SortingTwo<int>.Sort(arr, (x, y) => x > y);
            //foreach (int i in arr)
            //    Console.WriteLine(i); 
            #endregion
            #region Problem07
            //int[] arr = { 9, 8, 3, 4, 5, 6, 2, 1 };
            //SortingAlgorithm<int>.Sort(arr);
            //foreach (int i in arr) 
            //    Console.WriteLine(i); 
            #endregion
            #region Problem08
            //Employee[] employees =
            //    {
            //    new Employee(1, "Ali", 12000),
            //    new Employee(2, "Mona", 15000),
            //    new Employee(3, "Sara", 15000),
            //    new Employee(4, "Omar", 12000),
            //    new Employee(5, "Khaled", 18000)
            //    };
            //Func<Employee, Employee, bool> CompareFunc =
            //    (e1, e2) =>
            //    {
            //        if (e1.Salary == e2.Salary)
            //            return e1?.Name.Length > e2?.Name.Length;
            //        return e1.Salary > e2.Salary;
            //    };
            //SortingTwo<Employee>.Sort(employees, CompareFunc);
            //foreach (Employee e in employees)
            //    Console.WriteLine(e); 
            #endregion
            #region Problem09
            //int DefaultInt = SortingTwo<int>.GetDefult();
            //Console.WriteLine(DefaultInt);
            //double DefaultDouble = SortingTwo<double>.GetDefult();
            //Console.WriteLine(DefaultDouble);
            //string DefaultString = SortingTwo<string>.GetDefult();
            //Console.WriteLine(DefaultString);
            //bool DefaultBool = SortingTwo<bool>.GetDefult();
            //Console.WriteLine(DefaultBool); 
            #endregion
            #region Problem10
            //Employee[] employees =
            //    {
            //    new Employee(1, "Ali", 12000),
            //    new Employee(2, "Mona", 15000),
            //    new Employee(3, "Sara", 15000),
            //    new Employee(4, "Omar", 12000),
            //    new Employee(5, "Khaled", 18000)
            //    };
            //Employee[] ClonEmployee = new Employee[employees.Length]; 
            // for (int i = 0;i < employees.Length;i++)
            // {
            //    ClonEmployee[i] =(Employee) employees[i].Clone();
            // }
            // SortingTwo<Employee>.Sort(ClonEmployee,(e1,e2) => e1.Salary > e2.Salary);
            //foreach (Employee employee in ClonEmployee)
            //    Console.WriteLine(employee); 
            #endregion
            #region Problem11
            //List<string> items = new List<string> { "ali", "ahmed", "Mohamed" };
            //var upper = ApplyTransformation(items,s => s.ToUpper());
            //foreach (string s in upper)
            //    Console.WriteLine(s);
            //var reversed = ApplyTransformation(items, s => new string (s.Reverse().ToArray()));
            //foreach (string s in reversed)
            //    Console.WriteLine(s); 
            #endregion
            #region Problem12
            //int a = 5, b = 10;
            //int sum = ApplyOperations(a, b,(x,y) => x +y );
            //Console.WriteLine(sum);
            //int mult = ApplyOperations(a,b,(x,y) => x * y);
            //Console.WriteLine(mult);
            //int dive  = ApplyOperations(a,b, (x,y) => x / y);
            //Console.WriteLine(dive); 
            #endregion












        }
    }
}



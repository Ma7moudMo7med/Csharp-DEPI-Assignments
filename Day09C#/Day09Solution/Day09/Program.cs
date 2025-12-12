using Day09.Class_Static;
using Day09.Inheritance;
using System;
using System.Drawing;

namespace Day09
{
    internal class Program
    {
        #region EnumPro1
        enum Weekdays
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
        #endregion
        #region EnumPro2
        enum Grade : short
        {
            F = 1,
            D,
            C,
            B,
            A
        }
        #endregion
        #region EnumPro7
        enum GenderDefault
        {
            Male,
            Female
        }
        enum Gender : byte
        {
            Male,
            Female
        }
        #endregion
        #region EnumPro9
        enum Grades
        {
            A,
            B,
            C,
            D,
            f
        } 
        #endregion
        class Helper<T> where T : IComparable
        {
            public static void Swap(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
            public static void SearchArr(T[] arr, T value)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].Equals(value))
                    {
                        Console.WriteLine(arr[i]);
                        return;
                    }
                }
                Console.WriteLine($"{value} not found in the array");
            }
            public static T Max(T a, T b)
            {
                return a.CompareTo(b) > 0 ? a : b;
            }
            public static void ReplaceArray(T[] arr, T OldValue,T NewValue)
            {
                for(int i = 0; i < arr.Length ;i++)
                {
                    if(arr[i].Equals(OldValue))
                    {
                        arr[i] = NewValue;
                    }

                }
            }
            public static T[] ReverseArray(T[] arr)
            {
                Array.Reverse(arr);
                return arr;
            }

        }
        class Stack<T>
        {
            private T[] items;
            private int top;
            private int MaxSize;

            public Stack(int size)
            {
                items = new T[size];
                top = -1;
                MaxSize = size;
            }
            public void Push(T item)
            {
                if(top == MaxSize -1)
                {
                    Console.WriteLine("Stack Overflow");
                    return;
                }
                items[++top] = item;
            }
            public T Pop()
            {
                if(top == -1)
                {
                    Console.WriteLine("Stack Underflow");
                    return default(T);
                }
                return items[top--];
            }
            public T Peek()
            {
                if (top == -1)
                {
                    Console.WriteLine("Stack is empty");
                    return default(T);
                }
                return items[top];
            }

        }

        public static void Swapping<T>(T [] arr ,T element1 ,T element2)
        {
            int index1 = Array.IndexOf(arr, element1);
            int index2 = Array.IndexOf(arr, element2);
            if(index1 == -1 || index2 == -1)
            {
                Console.WriteLine("One or both elements not found in the array");
                return;
            }
            T temp = arr[index1];
            arr[index1] = arr[index2];
            arr[index2] = temp;
        }
            
        public static void Swap(ref Rectangle r1, ref Rectangle r2)
        {
            Rectangle temp = r1;
            r1 = r2;
            r2 = temp;
        }

        public static T MaxElement<T>(T[] arr) where T : IComparable
        {
            if (arr == null || arr.Length ==0)
            {
                Console.WriteLine("Array is null or empty"); 
            }
            T max = arr[0];
            foreach (T item in arr)
            {
                if (item.CompareTo(max) > 0)
                {
                    max = item;
                }
            }
            return max;
        }

        static void Main(string[] args)
        {
            #region Part01
            #region Problem01
            //foreach (Weekdays day in Enum.GetValues(typeof(Weekdays)))
            //{
            //    Console.WriteLine($"{day} is day number {(int)day} of the week.");
            //} 
            #endregion
            #region Problem02
            //foreach (Grades grade in Enum.GetValues(typeof(Grades)))
            //{
            //    Console.WriteLine($"{grade} has a numeric value of {(short)grade}.");
            //} 
            #endregion
            #region Problem04
            //Parent parent = new Parent();
            //parent.Salary = 10000;
            //Child child = new Child();
            //child.Salary = 15000;
            //parent.DisplaySalary();
            //child.DisplaySalary(); 
            #endregion
            #region Problem05
            //double Parperimeter = Utility.Parperimeter(5, 10);
            // Console.WriteLine("Parperimeter: " + Parperimeter); 
            #endregion
            #region Problem06
            //ComplexNumber c1 = new ComplexNumber() { Real = 2, Imaginary = 3 };
            //ComplexNumber c2 = new ComplexNumber() { Real = 4, Imaginary = 5 };
            //ComplexNumber c3 = c1 * c2;
            //Console.WriteLine(c1);
            //Console.WriteLine(c2);
            //Console.WriteLine("-----");
            //Console.WriteLine(c3);
            #endregion
            #region Problem07
            //Console.WriteLine($"Size of GenderDefault (int): {sizeof(GenderDefault)} bytes");
            //Console.WriteLine($"Size of Gender (byte): {sizeof(Gender)} bytes"); 
            #endregion
            #region Problem08
            //double Temp = Utility.CelsiusToFahrenheit(37);
            //Console.WriteLine("Fahrenheit: " + Temp);
            //double Temp2 = Utility.FahrenheitToCelsius(98.6);
            //Console.WriteLine("Celsius: " + Temp2); 
            #endregion
            #region Problem09
            //Console.WriteLine("Enter a grade (A,,B,C,D,F) : ");
            //string input = Console.ReadLine();
            //if (Enum.TryParse(input, true, out Grades grade))
            //{
            //    switch (grade)
            //    {
            //        case Grades.A:
            //            Console.WriteLine("Excellent");
            //            break;
            //        case Grades.B:
            //            Console.WriteLine("Very Good");
            //            break;
            //        case Grades.C:
            //            Console.WriteLine("Good");
            //            break;
            //        case Grades.D:
            //            Console.WriteLine("Pass");
            //            break;
            //        case Grades.f:
            //            Console.WriteLine("Fail");
            //            break;
            //        default:
            //            Console.WriteLine("Invalid grade");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid grade (A, B, C, D, F).");
            //} 
            #endregion
            #region Problem10
            //Employee[] employees = new Employee[3]
            //{
            //    new Employee { Id = 1, Name = "Alice", Salary = 50000 },
            //    new Employee { Id = 2, Name = "Bob", Salary = 60000 },
            //    new Employee { Id = 3, Name = "Charlie", Salary = 70000 }
            //};
            //Employee empToFind = new Employee { Id = 2, Name = "Bob", Salary = 60000 };
            //Employee employee = new Employee { Id = 4, Name = "David", Salary = 80000 };
            //Helper<Employee>.SearchArr(employees, empToFind);
            //Helper<Employee>.SearchArr(employees, employee); 
            #endregion
            #region Problem11
            //int value = Helper<int>.Max(10, 100);
            //Console.WriteLine(value);
            //Employee employee = new Employee() { Id = 1 ,Name = "Ali " , Salary = 5000};
            //Employee employee2 = new Employee() { Id = 2, Name = "Ahmed ", Salary = 5500 };
            //Employee value2  = Helper<Employee>.Max(employee, employee2);
            //Console.WriteLine(value2); 
            #endregion
            #region Problem12
            // int[] arr = { 1, 2, 3 , 1 , 2 , 3 , 4 , 1 , 2 , 3};
            // Helper<int>.ReplaceArray(arr, 1, 99);
            //foreach (int i in arr)
            //     Console.WriteLine(i);
            // ------------------------------------------------------------------
            //Employee[] employees = new Employee[3]
            //{
            //    new Employee { Id = 1, Name = "Alice", Salary = 50000 },
            //    new Employee { Id = 2, Name = "Bob", Salary = 60000 },
            //    new Employee { Id = 3, Name = "Charlie", Salary = 70000 }
            //};
            //Helper<Employee>.ReplaceArray(employees,new Employee { Salary = 50000 }, new Employee { Salary = 60000 });
            //foreach (Employee emp in employees)
            //{
            //    Console.WriteLine(emp);
            //} 
            #endregion
            #region Problem13
            //Rectangle r1 = new Rectangle() { Length = 10, Width = 20 };
            //Rectangle r2 = new Rectangle() { Length = 30, Width = 40 };
            //Console.WriteLine("Before Swap:");
            //Console.WriteLine($"r1: {r1}");
            //Console.WriteLine($"r2: {r2}");
            //Swap(ref r1, ref r2);
            //Console.WriteLine("After Swap:");
            //Console.WriteLine($"r1: {r1}");
            //Console.WriteLine($"r2: {r2}"); 
            #endregion
            #region Problem14
            //Department dept1 = new Department() { DeptId = 101, DeptName = "IT" };
            //Department dept2 = new Department() { DeptId = 102, DeptName = "HR" };
            //Employee[] employees = new Employee[3]
            //{
            //    new() { Id = 1, Name = "Alice", Salary = 50000 , department = dept1 },
            //    new Employee { Id = 2, Name = "Bob", Salary = 60000 ,department = dept2},
            //    new Employee { Id = 3, Name = "Charlie", Salary = 70000 , department = dept1}
            //};
            //Helper<Employee>.SearchArr(employees, new Employee { department = dept1 }); 
            #endregion
            #region Problem15
            //Circle circle = new Circle() { Color = "Red", Radius = 5.5 };
            //Circle circle2 = new Circle() { Color = "Blue", Radius = 7.5  };
            //Circle circle3 = new Circle() { Color = "Red", Radius = 5.5 };
            //// using Equals method with struct compering between values of struct 
            //// because struct is value type 
            //if (circle.Equals(circle2))
            //{
            //    Console.WriteLine("circle is equal to circle2");
            //}
            //else
            //{
            //    Console.WriteLine("circle is not equal to circle2");
            //}
            //// can not using == operator with struct unless we overload it
            //// because struct not overload it by default
            //if (circle == circle3)
            //{
            //    Console.WriteLine("circle is equal to circle3");
            //}
            //else
            //{
            //    Console.WriteLine("circle is not equal to circle3");
            //} 
            #endregion
            #endregion
            #region Part02
            #region Problem01
            //int[] arr = { 1, 2, 3, 4, 5 };
            //string[] strings = { "apple", "banana", "cherry" };
            //strings = Helper<string>.ReverseArray(strings);
            //foreach (string s in strings)
            //{
            //    Console.WriteLine(s);
            //}
            //int[] reversedArr = Helper<int>.ReverseArray(arr);
            //Console.WriteLine("Reversed Array:");
            //foreach (int i in reversedArr)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion
            #region Problem02
            //Stack<String> str = new Stack<string>(2);
            //str.Push("ali");
            //str.Push("Ahmed");
            //str.Push("ali"); // Console.WriteLine("Stack Overflow");
            //Console.WriteLine(str.Peek());
            //Console.WriteLine(str.Pop());
            //Stack<int> stack = new Stack<int>(3);
            //stack.Push(5);
            //stack.Push(6);
            //stack.Push(7);
            //stack.Push(10); // Console.WriteLine("Stack Overflow");
            //Console.WriteLine(stack.Peek());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Peek()); 
            #endregion
            #region Problem03
            //int[] arr = { 1, 2, 3, 4, 5 };
            //Swapping<int>(arr, 2, 10);
            //foreach (int i in arr)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion
            #region Problem04
            //int[] arr = { 1, 2, 3, 10, 5 };
            //Console.WriteLine( MaxElement(arr)); 
            #endregion
            #endregion

















        }

    }
    
}

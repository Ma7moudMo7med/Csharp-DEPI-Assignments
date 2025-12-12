using System;

namespace Day06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem 1
            //Point point = new Point(3, 4);
            //Point point2 = new Point();
            // Console.WriteLine(point);
            // Console.WriteLine(point2); 
            #endregion
            #region Problem 2
            //TypeA typeA = new TypeA(1, 2, 3);
            ////Console.WriteLine(typeA);
            ////typeA.G = 5; // Changing the internal field G
            ////typeA.H = 6; // Changing the public field H
            ////// typeA.F = 5; // This line will cause a compile-time error because F is private

            ////Console.WriteLine(typeA.G); // Accessing the internal field G
            ////Console.WriteLine(typeA.H); // Accessing the public field H
            ////// Console.WriteLine(typeA.F); // This line will cause a compile-time error because F is private Cannot access private fields outside the class
            ////typeA.Print(); // This will print F, G, and H because Print is a public method of TypeA
            ////// can access private field F using GetF and SetF methods
            ////typeA.SetF(10); // Setting the private field F using the SetF method
            ////Console.WriteLine(typeA.GetF()); // Getting the private field F using the GetF method
            //// Using properties to get and set the private field F
            ////typeA.F = 10; // Setting the private field F using the property
            ////Console.WriteLine(typeA.F); // Getting the private field F using the property 
            #endregion
            #region Problem 3
            //Employee emp1 = new Employee(1, "John Doe", 50000);
            //Employee emp2 = new Employee();
            //emp2.EmpId = 2;
            //emp2.SetName("Jane Smith");
            //emp2.Salary = 60000;
            //Console.WriteLine(emp1);
            //Console.WriteLine(emp2);
            //Console.WriteLine(emp2.GetName()); 
            #endregion
            #region Problem 4,5
            //Point1 point1 = new Point1(3, 4);
            //Point1 point2 = new Point1(5);
            //Console.WriteLine(point1); // Output: (3, 4)
            //Console.WriteLine(point2); // Output: (5, 0) 
            #endregion






        }

    }
}

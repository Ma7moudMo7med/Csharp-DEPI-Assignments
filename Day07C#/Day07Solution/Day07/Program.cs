using System;

namespace Day07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem01
            //Car car = new Car();
            //Car car1 = new Car(1);
            //Car car2 = new Car(2, "Toyota");
            //Car car3 = new Car(3, "Honda", 25000.00m);
            //  Console.WriteLine(car);
            //  Console.WriteLine(car1);
            //  Console.WriteLine(car2);
            //  Console.WriteLine(car3); 
            #endregion
            #region Problem02
            //Calculator calculator = new Calculator();
            //Console.WriteLine("Sum of 1 and 2: " + calculator.Sum(1, 2));// Calls the first method
            //Console.WriteLine("Sum of 1, 2, and 3: " + calculator.Sum(1, 2, 3));// Calls the second method
            //Console.WriteLine("Sum of 1.5 and 2.5: " + calculator.Sum(1.5, 2.5));// Calls the third method 
            #endregion
            #region Problem03
            //Child child = new Child(1, 2, 3);
            //Parent parent = new Parent(4, 5);
            //Console.WriteLine(child); // Calls Child's ToString method
            //Console.WriteLine(parent); // Calls Parent's ToString method 
            #endregion
            #region Problem04
            //Parent parent = new Parent(4, 5);
            //Child child = new Child(1, 2, 3);
            //Console.WriteLine("Parent Product: " + parent.Product()); // Calls Parent's Product method
            //Console.WriteLine("Child Product (using new): " + child.Product()); // Calls Child's Product method using new keyword

            //parent = child; // Upcasting
            //// call using new keyword 
            //Console.WriteLine("Upcasted Parent Product: " + parent.Product()); // output is 2 ---- 1 * 2
            ////call using ovrride key word 
            //Console.WriteLine("Upcasted Parent Product: " + parent.Product()); // output is 6 ------ 1 * 2 * 3 
            #endregion
            #region Problem05
            //Parent parent = new Parent(4, 5);
            //Child child = new Child(1, 2, 3);
            //Console.WriteLine("Parent Product: " + parent); // Calls Parent's ToString method
            //Console.WriteLine("Child Product: " + child); // Calls Child's ToString method 
            #endregion
            // some Questions to think about: interface, abstract class 
            // can not solve because I didn't explain it.
        }
    }
}

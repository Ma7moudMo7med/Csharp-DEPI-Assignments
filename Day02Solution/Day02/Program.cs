using System;
using System.Runtime.InteropServices;

namespace Day02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem01
            //// Declare and initialize two integer variables
            //int x = 10; // x holds the value 10
            //int y = 20; // y holds the value 20
            //// Declare a third variable to hold the sum of x and y
            //int sum = x + y; // sum holds the value of x + y, which is 30
            ///*
            // Print the value of 'sum' to the console.
            //  The expected output is: 30
            // */
            //Console.WriteLine(sum); // Output the value of sum to the console 
            #endregion
            #region Problem02
            //What is the shortcut to comment and uncomment a selected block of code in Visual
            //Studio? Ctrl + K, Ctrl + C to comment and Ctrl + K, Ctrl + U to uncomment.
            #endregion
            #region Problem03
            //Problem: Identify and fix the errors in this code snippet: 
            //int x = "10"; compile error Data Type Mismatch
            //console.WriteLine(x + y); compile error Undeclared variable y and syntax error wrong writing of Console
            #endregion
            #region Problem04
            //Explain the difference between a runtime error and a logical error with examples
            //Runtime Error: A runtime error occurs while the program is running, causing it to crash or behave unexpectedly.
            //Example: Dividing by zero will cause a runtime error.
            //Logical Error: A logical error occurs when the program runs without crashing, but produces incorrect results.
            //Example: Using the wrong formula to calculate the area of a circle, such as using the diameter instead of the radius.
            #endregion
            #region Problem05
            ////Declare variables using proper naming conventions to store: 
            //string FullName = "Mohamed Ahmed"; // Full name of the person
            //int age = 22; // Age of the person
            //double salary = 5000.00; // Salary of the person
            //bool isStudent = false; // Indicates if the person is a student
            #endregion
            #region Problem06
            //Why is it important to follow naming conventions such as PascalCase in C#? 
            //Following naming conventions like PascalCase in C# is important for several reasons:
            //1. Readability: PascalCase improves the readability of code, making it easier to understand and maintain.
            //2. Consistency: It provides a consistent way to name classes, methods, and properties, which helps developers quickly identify their purpose.
            //3. Collaboration: When working in teams, following naming conventions ensures that all team members can understand each other's code without confusion.
            //4. Professionalism: It reflects professionalism and attention to detail, which is important in software development.
            #endregion
            #region Problem07
            //point p1 = new point(); // Create an instance of the point class
            //point p2 = new point();
            //p1.x = 10; // Assign value to x coordinate of p1
            //p1.y = 20; // Assign value to y coordinate of p1
            //p2.x = 30; // Assign value to x coordinate of p2
            //p2=p1; // Assign p1 to p2, now both point to the same object
            //Console.WriteLine(p1.x + p2.x); // Output the sum of x coordinates of p1 and p2
            #endregion
            #region Problem08
            //Explain the difference between value types and reference types in terms of memory allocation.
            //Value Types: Value types store their data directly in memory. When you assign a value type variable to another, a copy of the value is made.
            //Examples of value types include int, float, double, and struct. They are stored on the stack.
            //Reference Types: Reference types store a reference to the memory location where the data is stored. When you assign a reference type variable to another, both variables point to the same memory location 4 byet.
            //Examples of reference types include classes, arrays, and strings. They are stored on the heap.
            //In summary, value types hold the actual data, while reference types hold a reference to the data's location in memory.
            #endregion
            #region Problem09
            //int x = 15; // Declare and initialize an integer variable x with the value 15
            //int y = 4; // Declare and initialize another integer variable y with the value 4
            //// Calculate the sum of x and y
            //int sum = x + y; // sum holds the value of x + y, which is 19
            //// Calculate the difference between x and y
            //int difference = x - y; // difference holds the value of x - y, which is 11
            //// Calculate the product of x and y
            //int product = x * y; // product holds the value of x * y, which is 60
            //// Calculate the quotient of x divided by y
            //double quotient = (double)x / y; // quotient holds the value of x / y, which is 3.75
            //// Calculate the remainder of x divided by y
            //int remainder = x % y; // remainder holds the value of x % y, which is 3
            //// Print the results to the console
            //Console.WriteLine($"Sum: {sum}"); // Output the sum to the console
            //Console.WriteLine($"Difference: {difference}"); // Output the difference to the console
            //Console.WriteLine($"Product: {product}"); // Output the product to the console
            //Console.WriteLine($"Quotient: {quotient}"); // Output the quotient to the console
            //Console.WriteLine($"Remainder: {remainder}"); // Output the remainder to the console
            #endregion
            #region Problem10
            //// What will be the output of the following code? Explain why:
            //int a = 2; int b = 7;
            //Console.WriteLine(a % b);// Output: 2
            //// Explanation: The modulus operator (%) returns the remainder of the division of a by b.
            //// In this case, 2 divided by 7 gives a quotient of 0 and a remainder of 2, so the output is 2.
            #endregion
            #region Problem11
            ////Write a program that checks if a given number is both: 
            //// Greater than 10.
            ////Even.
            //Console.WriteLine("Enter your number");
            //int x = int.Parse(Console.ReadLine());
            //if (x > 10 && x % 2 == 0) 
            //{
            //    Console.WriteLine("The number is greater than 10 and even.");
            //}
            //else if (x > 10)
            //{
            //    Console.WriteLine("The number is greater than 10 but not even.");
            //}
            //else if (x % 2 == 0)
            //{
            //    Console.WriteLine("The number is even but not greater than 10.");
            //}
            //else
            //{
            //    Console.WriteLine("The number is neither greater than 10 nor even.");
            //}
            #endregion
            #region Problem12
            //  How does the && (logical AND) operator differ from the & (bitwise AND) operator?
            //The && (logical AND) operator is used to combine two boolean expressions and returns true only if both expressions are true. It short-circuits, meaning if the first expression is false, it does not evaluate the second expression.
            //The & (bitwise AND) operator is used to perform a bitwise operation on two integer values, comparing each bit and returning a new integer where each bit is set to 1 if both corresponding bits in the operands are 1. It evaluates both operands regardless of the first operand's value.
            //For example:
            //int a = 5; // Binary: 0101
            //int b = 3; // Binary: 0011
            //int result = a & b; // result will be 1 (Binary: 0001)
            //bool condition1 = true;
            //bool condition2 = false;
            //bool logicalResult = condition1 && condition2; // logicalResult will be false

            #endregion
            #region Problem13 
            //Console.WriteLine("Enter a double value:");
            //double userInput = double.Parse(Console.ReadLine());
            //// Explicit casting: double to int
            //int castedValue = (int)userInput; // Cast the double to an int
            //// Implicit casting: int to double
            //double implicitValue = castedValue; // This is implicit casting, not needed here but shown for clarity
            //Console.WriteLine("original double value: " + userInput);
            //Console.WriteLine("Casted int value: " + castedValue);
            //Console.WriteLine("Implicit double value: " + implicitValue);
            #endregion
            #region Problem14
            //Why is explicit casting required when converting a double to an int?
            //Explicit casting is required when converting a double to an int because a double can hold decimal values, while an int can only hold whole numbers.
            //When you convert a double to an int, you may lose the fractional part of the number, and explicit casting makes it clear that you are intentionally discarding that information.
            //For example:
            //double myDouble = 9.99; // A double value with a decimal part
            //int myInt = (int)myDouble; // Explicit casting from double to int
            //Console.WriteLine(myInt); // Output: 9, the decimal part is discarded
            #endregion
            #region Problem15
            //Console.WriteLine("Enter your Age");
            ////Prompts the user for their age as a string.
            //string userInput = Console.ReadLine();
            ////Converts the string input to an integer.
            //int age = int.Parse(userInput);
            ////Checks if the age is greater than 0
            //if (age > 0)
            //{
            //    //If the age is valid, it prints a message with the user's age.
            //    Console.WriteLine($"Your age is {age} years old.");
            //}
            //else
            //{
            //    //If the age is not valid, it prints an error message.
            //    Console.WriteLine("Invalid age entered. Please enter a positive number.");
            //}


            #endregion
            #region Problem16
            //What exception might occur if the input is invalid and how can you handle it
            //If the input is invalid, such as entering a non-numeric value when an integer is expected, a FormatException may occur.
            #endregion
            #region Problem17
            //Write a program that demonstrates the difference between prefix and postfix increment operators using a variable x.
            //int x = 5; // Initialize x with a value of 5
            //Console.WriteLine(++x); // Prefix increment: increments x by 1 and then prints it, output will be 6
            //Console.WriteLine(x++); // Postfix increment: prints x (which is now 6) and then increments it by 1, output will be 6
            //Console.WriteLine(x); // Prints the current value of x, which is now 7 after the postfix increment
            #endregion
            #region Problem18
            int x = 5;
            int y = ++x + x++; // Prefix increment x to 6, then use it in the expression, then post-increment x to 7
            Console.WriteLine($"x: {x}, y: {y}"); // Output will be x: 7, y: 12
            // Explanation:
            // 1. The prefix increment `++x` increments x to 6 and uses it in the expression.
            // 2. The value of `x` is now 6, and then `x++` uses the current value (6) in the expression and increments it to 7 after the expression is evaluated.
            // 3. Therefore, `y` becomes 6 (from `++x`) + 6 (from `x++` before it was incremented), resulting in `y = 12`.
            // 4. Finally, `x` is now 7 after the postfix increment.
            #endregion

        }
    }
    class point
    {
        public int x;
        public int y;
    }
}

using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Transactions;
using System.Collections.Generic;


namespace Day05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Problem 1
            //try
            //{
            //    Console.WriteLine("Enter The First Number: ");
            //    int num1 = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter The Second Number: ");
            //    int num2 = int.Parse(Console.ReadLine());
            //    double result = (double) num1 / num2 ;
            //    Console.WriteLine("The Result is: " + result);
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine("Error: Division by zero is not allowed.");
            //}
            //catch (FormatException ex)
            //{
            //    Console.WriteLine("Error: Invalid input format. Please enter valid integers.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("An unexpected error occurred: " + ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Operation complete");
            //}

            //solve problem by Function 
            // DivideTwoNumber();
            #endregion
            #region Problem 2
            //TestDefensiveCode();
            #endregion
            #region Problem 3
            //int? X = null;
            //// Using the null-coalescing operator to assign a default value if X is null
            //X ??= 10; // If X is null, assign it the value 10
            //// If X is not null, it retains its value
            //Console.WriteLine($"The value of X is: {X}");
            //if (X.HasValue)
            //{
            //    Console.WriteLine($"X has a value: {X.Value}");
            //}
            //else
            //{
            //    Console.WriteLine("X is null");
            //}
            //// Using the null-coalescing operator to provide a default value
            //// Checking if X has a value and assigning it to a variable
            //X = X.HasValue ? X.Value : 0; // This will return the value of X if it has one, otherwise it will return 0
            //Console.WriteLine($"The value of X after checking is: {X}");
            #endregion
            #region Problem 4
            //int[] arr = new int[5] {1,2,3,4,5};
            //try
            //{
            //     Console.WriteLine(arr[5]); // This will throw an IndexOutOfRangeException    
            //}
            //catch (IndexOutOfRangeException ex)
            //{
            //    Console.WriteLine("Error: Index out of range. Please check the array index.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("An unexpected error occurred: " + ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Array access operation complete");
            //}
            #endregion
            #region Problem 5
            //int[,] arr = new int[3, 3];
            //int sumRow = 0;
            //int sumCol = 0;
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        try
            //        {
            //            Console.WriteLine($"Enter value for arr[{i},{j}]: ");
            //            arr[i, j] = int.Parse(Console.ReadLine());
            //            sumRow += arr[i, j]; // Sum for the current row
            //        }
            //        catch (FormatException ex)
            //        {
            //            Console.WriteLine("Error: Invalid input format. Please enter a valid integer.");
            //            j--; // Decrement j to retry the current cell
            //        }
            //        catch (Exception ex)
            //        {
            //            Console.WriteLine("An unexpected error occurred: " + ex.Message);
            //        }
            //        if (j == arr.GetLength(1) - 1) // If we are at the last column of the current row
            //        {
            //            Console.WriteLine($"Sum of row {i} is: {sumRow}");
            //            sumRow = 0; // Reset sum for the next row
            //        }
            //    }
            //}
            //    // Calculate column sums
            //    if (i <= arr.GetLength(0) - 1)
            //    {
            //        int currentColumn = 0; // Reset column sum for each row
            //        sumCol += arr[i, currentColumn]; // Assuming we want to sum the first column for simplicity
            //        if (i == arr.GetLength(0) - 1) // If we are at the last row
            //        {
            //            Console.WriteLine($"Sum of column 0 is: {sumCol}");
            //            sumCol = 0; // Reset sum for the next column
            //            currentColumn++;// Move to the next column
            //            while (currentColumn < arr.GetLength(1))
            //            {
            //                for (int k = 0; k < arr.GetLength(0); k++)
            //                {
            //                    sumCol += arr[k, currentColumn];
            //                }
            //                Console.WriteLine($"Sum of column {currentColumn} is: {sumCol}");
            //                sumCol = 0; // Reset sum for the next column
            //                currentColumn++;
            //            }
            //        }

            //    }
            //}
            // -------------------------------------------------------------------------------------
            //other way to calculate the sum of columns
            //for (int j = 0; j < arr.GetLength(1); j++)
            //{
            //    sumCol = 0; // Reset column sum for each column
            //    for (int i = 0; i < arr.GetLength(0); i++)
            //    {
            //        sumCol += arr[i, j];
            //    }
            //    Console.WriteLine($"Sum of column {j} is: {sumCol}");
            //}
            #endregion
            #region Problem 6
            //int[][] arr = new int[3][];
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    Console.WriteLine($"Enter the size of row {i + 1}: ");
            //    int size;
            //    while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
            //    {
            //        Console.WriteLine("Invalid input. Please enter a positive integer for the size of the row.");
            //    }
            //    arr[i] = new int[size]; // Initialize each row with increasing size
            //    int sumRow = 0; // Initialize sum for the current row
            //    for (int j = 0; j < arr[i].Length; j++)
            //    {
            //        try
            //        {
            //            Console.WriteLine($"Enter value for arr[{i}][{j}]: ");
            //            arr[i][j] = int.Parse(Console.ReadLine());
            //            sumRow += arr[i][j]; // Sum for the current row
            //        }
            //        catch (FormatException ex)
            //        {
            //            Console.WriteLine("Error: Invalid input format. Please enter a valid integer.");
            //            j--; // Decrement j to retry the current cell
            //        }
            //        catch (Exception ex)
            //        {
            //            Console.WriteLine("An unexpected error occurred: " + ex.Message);
            //        }
            //    }
            //    Console.WriteLine($"Sum of row {i + 1} is: {sumRow}");
            //    if(i == arr.GetLength(0) - 1) // If we are at the last row
            //        Console.ReadKey();
            //}
            #endregion
            #region problem 7
            //Console.Write("Enter an integer number: ");
            //string? input = Console.ReadLine();

            //if (int.TryParse(input, out int number))
            //{
            //    // 1- Boxing
            //    object boxedValue = number;
            //    Console.WriteLine("Boxed value: " + boxedValue);

            //    // 2- Unboxing 
            //    try
            //    {
            //        int unboxedValue = (int)boxedValue;
            //        Console.WriteLine("Unboxed value: " + unboxedValue);
            //    }
            //    catch (InvalidCastException ex)
            //    {
            //        Console.WriteLine("Invalid cast during unboxing: " + ex.Message);
            //    }

            //    // 3- Unboxing
            //    object boxedString = "Hello";
            //    try
            //    {
            //        int wrongUnbox = (int)boxedString; 
            //        Console.WriteLine("Wrong unboxed value: " + wrongUnbox);
            //    }
            //    catch (InvalidCastException ex)
            //    {
            //        Console.WriteLine("Error during wrong unboxing: " + ex.Message);
            //    }
            //}
            //else
            //    Console.WriteLine("Invalid number entered.");
            #endregion
            #region Problem 8
            // Demonstrates boxing by assigning a value type to an object.
            //Console.WriteLine("Enter the number ")
            //int number = 14;
            //object boxedNumber = number;
            //Console.WriteLine("Boxed value: " + boxedNumber);
            //// Demonstrates unboxing and checks for invalid cast exceptions. 
            //try
            //{
            //    int unboxedNumber = (int)boxedNumber;
            //    Console.WriteLine("Unboxed value: " + unboxedNumber);
            //}catch(InvalidCastException ex)
            //{
            //    Console.WriteLine("Invalid cast: " + ex.Message);
            //}


            #endregion
            #region Problem 9
            //int num1=5, num2=10, Sum, Mult;
            //SumAndMultiply(num1,num2, out Sum, out Mult);
            //Console.ReadKey();
            #endregion
            #region Problem 10 
            //string message = "Hello, World!";
            //int count = 3; // Default count is 5, but we can change it
            //// calling the function with default count
            //PrintMessage(message);
            //// calling the function with a specific count
            //PrintMessage(message, count);
            //// calling the function using named arguments
            //PrintMessage(count: 10 ,Message: "Hello, World!");
            //Console.ReadKey();
            #endregion
            #region Problem 11
            //int[]? numbers = null;
            //Console.WriteLine("Length of numbers array: " + numbers?.Length);

            //numbers = new int[] { 10, 20, 30 };

            //Console.WriteLine("Length of numbers array: " + numbers?.Length);

            //Console.WriteLine("First element: " + numbers?[0]);

            #endregion
            #region Problem 12
            //Console.WriteLine("Enter a day of the week ");
            // string dayInput = Console.ReadLine();
            ////int dayNumber = dayInput.ToLower() switch
            ////{
            ////    "monday" => 1,
            ////    "tuesday" => 2,
            ////    "wednesday" => 3,
            ////    "thursday" => 4,
            ////    "friday" => 5,
            ////    "saturday" => 6,
            ////    "sunday" => 7,
            ////    _ => -1 
            ////};
            ////if (dayNumber != -1)
            ////    Console.WriteLine($"The number for {dayInput} is {dayNumber}.");
            ////else
            ////    Console.WriteLine("Invalid day entered.");
            ////----------------------------------------------------------------
            ////other solved
            //    switch (dayInput.ToLower())
            //{
            //    case "monday":
            //        Console.WriteLine($"The number for {dayInput} is 1.");
            //        break;
            //    case "tuesday":
            //        Console.WriteLine($"The number for {dayInput} is 2.");
            //        break;
            //    case "wednesday":
            //        Console.WriteLine($"The number for {dayInput} is 3.");
            //        break;
            //    case "thursday":
            //        Console.WriteLine($"The number for {dayInput} is 4.");
            //        break;
            //    case "friday":
            //        Console.WriteLine($"The number for {dayInput} is 5.");
            //        break;
            //    case "saturday":
            //        Console.WriteLine($"The number for {dayInput} is 6.");
            //        break;
            //    case "sunday":
            //        Console.WriteLine($"The number for {dayInput} is 7.");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid day entered.");
            //        break;
            //}
            //Console.ReadKey();
            #endregion
            #region Problem 13
            //int[] numbers = { 1, 2, 3, 4, 5 };
            //int sum = SumOfArray(numbers);
            //Console.WriteLine($"The sum of the array is: {sum}");
            //int sum2 = SumOfArray(10, 20, 30, 40, 50);
            //Console.WriteLine($"The sum of the array is: {sum2}");
            //Console.ReadKey();

            #endregion
            #endregion
            #region Part02
            #region Problem 1
            //int num = 6;
            //PrintNumRange(num);
            //Console.ReadKey();
            #endregion
            #region Problem 2
            //PrintMultiplicationTable(7);
            //Console.ReadKey();
            #endregion
            #region Problem 3
            //PrintEventNum(16);
            //Console.ReadKey(); 
            #endregion
            #region Problem 4
            //PrintPower(3, 4);
            //Console.ReadKey(); 
            #endregion
            #region Problem 5
            //Console.WriteLine("Enter a string to reverse:");
            //string str = Console.ReadLine();
            //string reversedStr = ReverseString(str);
            //Console.WriteLine($"The reversed string of '{str}' is: '{reversedStr}'");
            #endregion
            #region Problem 6
            //Console.WriteLine("Enter an integer: ");
            //int num = int.Parse(Console.ReadLine());
            //int revNum = ReverseNumber(num);
            //Console.WriteLine(revNum);
            //Console.ReadKey();
            #endregion
            #region Problem 7
            //Console.WriteLine("Enter the size of the array: ");
            //int size;
            //while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
            //{
            //    Console.WriteLine("Invalid input. Please enter a positive integer for the size of the array.");
            //}
            //int[] arr = new int[size];
            //Console.WriteLine("Enter the elements of the array: ");
            //for (int i = 0; i < size; i++)
            //{
            //    while (!int.TryParse(Console.ReadLine(), out arr[i]))
            //    {
            //        Console.WriteLine("Invalid input. Please enter a valid integer.");
            //    }
            //}
            //int longestDistance = FindLongestDistance(arr);
            //Console.WriteLine($"The longest distance between the same elements in the array is: {longestDistance}");
            //Console.ReadKey();


            #endregion
            #region Problem 8
            //Console.WriteLine("Enter a sentence: ");
            //string sentence = Console.ReadLine();
            //// Split the sentence into words
            //string[] words = sentence.Split(' ');
            //Array.Reverse(words); // Reverse the order of words
            //Console.WriteLine("Reversed sentence: ");
            //Console.WriteLine(string.Join(" ", words)); // Join the reversed words into a sentence
            //Console.ReadKey();

            #endregion
            #endregion
        }

        #region Part01_Funcion
        #region Problem 1 by Function
        //public static void DivideTwoNumber()
        //{
        //    try
        //    {
        //        Console.WriteLine("Enter The First Number: ");
        //         int num1 = int.Parse(Console.ReadLine());
        //        Console.WriteLine("Enter The Second Number: ");
        //         int num2 = int.Parse(Console.ReadLine());
        //        double result = (double)num1 / num2;
        //        Console.WriteLine("The Result is: " + result);
        //    }
        //    catch (DivideByZeroException)
        //    {
        //        Console.WriteLine("Error: Division by zero is not allowed.");
        //    }
        //    catch (FormatException)
        //    {
        //        Console.WriteLine("Error: Invalid input format. Please enter valid integers.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("An unexpected error occurred: " + ex.Message);
        //    }
        //    finally
        //    {
        //        Console.WriteLine("Operation complete");
        //    }
        //} 
        #endregion
        #region Problem 2 Function 
        //public static void TestDefensiveCode()
        //{
        //    int x ,y;
        //    do
        //    {
        //        Console.WriteLine("Enter a positive integer for X: ");
        //    }while (!int.TryParse(Console.ReadLine(), out x) || x <= 0);
        //    do
        //    {
        //        Console.WriteLine("Enter a positive integer for Y: ");
        //    } while (!int.TryParse(Console.ReadLine(), out y) || y <= 1);
        //    Console.WriteLine($"You entered valid values: X = {x}, Y = {y}");
        //}
        #endregion
        #region Problem 9 Function
        //public static void SumAndMultiply(int num1 , int num2 , out int Sum , out int Mult)
        //{
        //    Sum = num1 + num2;
        //    Mult = num1 * num2;
        //    Console.WriteLine($"The Sum of {num1} and {num2} is: {Sum}");
        //    Console.WriteLine($"The Multiplication of {num1} and {num2} is: {Mult}");
        //}
        #endregion
        #region Problem 10 Function 
        //public static void PrintMessage(string Message , int count = 5)
        //{
        //    for(int i = 0; i < count; i++)
        //    {
        //        Console.WriteLine(Message);
        //    }
        //}
        #endregion
        #region Problem 13 Function 
        //public static int SumOfArray(params int[] arr)
        //{
        //    int sum = 0;
        //    foreach (var item in arr)
        //       sum += item;
        //    return sum;
        //}
        #endregion
        #endregion
        #region Part02_Function
        #region Problem 1 Function
        //public static void PrintNumRange(int num)
        //{
        //    if (num < 1)
        //    {
        //        Console.WriteLine("Please enter a positive integer greater than 0.");
        //        return;
        //    }
        //    for (int i = 1; i <= num; i++)
        //    {
        //        Console.WriteLine(i);
        //    }
        //}
        #endregion
        #region Problem 2 Function
        //public static void PrintMultiplicationTable(int num)
        //{
        //    if (num < 1)
        //    {
        //       Console.WriteLine("Please enter a positive integer greater than 0.");
        //        return;
        //    }
        //    for (int i = 1; i <= 12; i++)
        //    {
        //        Console.WriteLine($"{num} x {i} = {num * i}");
        //    }
        //}
        #endregion
        #region Problem 3 Funcion 
        //public static void PrintEventNum(int num)
        //{
        //   for(int i = 2; i <= num; i += 2)
        //    {
        //        Console.WriteLine(i);
        //    }

        //}
        #endregion
        #region Problem 4 Funcion 
        //public static void PrintPower(int num, int power)
        //{
        //    if (num < 1 || power < 0)
        //    {
        //        Console.WriteLine("Please enter a positive integer for num and a non-negative integer for power.");
        //        return;
        //    }
        //    double result = Math.Pow(num, power);
        //    Console.WriteLine($"{num} raised to the power of {power} is: {result}");
        //}
        #endregion
        #region Problem 5 Function
        //public static string ReverseString(string str)
        //{
        //    char[] charArray = str.ToCharArray();
        //    Array.Reverse(charArray);
        //    string revStr = new string(charArray);
        //    return revStr;
        //}
        #endregion
        #region Problem 6 Funcion
        //public static int ReverseNumber(int num)
        //{
        //    int reverse = 0;
        //    while(num != 0 )
        //    {
        //        int digit = num % 10;
        //        reverse = reverse * 10 + digit;
        //        num /= 10;
        //    }
        //    return reverse;
        //}
        #endregion
        #region Problem 7 Function 
        //public static int FindLongestDistance(int[] arr)
        //{
        //    Dictionary<int, int> firstOccurrence = new Dictionary<int, int>();
        //    int longestDistance = -1;
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (!firstOccurrence.ContainsKey(arr[i]))
        //        {
        //            firstOccurrence[arr[i]] = i; // Store the first occurrence index
        //        }
        //        else
        //        {
        //            int distance = i - firstOccurrence[arr[i]];
        //            longestDistance = Math.Max(longestDistance, distance);
        //        }
        //    }
        //    return longestDistance == -1 ? 0 : longestDistance; // Return 0 if no repeating elements found

        //}
        #endregion


        #endregion
    }
}

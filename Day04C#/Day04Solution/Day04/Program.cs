using System;
using System.Threading.Channels;
using System.Xml.Linq;


namespace Day04
{

    #region Problem 2, -- part02
    //enum DayOfWeek
    //{
    //    Monday = 1,
    //    Tuesday,
    //    Wednesday,
    //    Thursday,
    //    Friday,
    //    Saturday,
    //    Sunday
    //}
    #endregion
    #region Problem 8 -- part01
    //enum month
    //{
    //    January = 1,
    //    February,
    //    March,
    //    April,
    //    May,
    //    June,
    //    July,
    //    August,
    //    September,
    //    October,
    //    November,
    //    December
    //} 
    #endregion
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Part01
            #region Problem 1
            //// Initializes a one-dimensional array in three different ways
            //int[] arr1 = new int[3] { 1, 2, 3 };
            //int[] arr2 = new int[] { 1, 2, 3 };
            //int[] arr3 = { 1, 2, 3 };
            //// Assigns values to each element in the array and prints them. 
            //Console.WriteLine(arr3[0]);
            //Console.WriteLine(arr3[1]);
            //Console.WriteLine(arr3[2]);
            //for (int i = 0; i < arr1.Length; i++)
            //    Console.WriteLine(arr1[i]);
            //foreach (int item in arr2)
            //    Console.WriteLine(item);
            ////Demonstrates an IndexOutOfRangeException.
            //Console.WriteLine(arr1[3]); // Uncommenting this line will throw an IndexOutOfRangeException
            //for (int i = 0; i <= arr1.Length; i++)
            //    Console.WriteLine(arr1[i]); 
            #endregion
            #region Problem 2
            //Create two arrays (arr1 and arr2).
            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 4, 5, 6 };
            ////Perform a shallow copy and demonstrate how modifying one affects the other. 
            //arr2 = arr1; // Shallow copy
            //arr2[0] = 10; // Modifying arr2
            //Console.WriteLine(arr1[0]); // Output will be 10, showing that arr1 is affected by changes to arr2
            //// because arr2 is a reference to arr1 
            ////Perform a deep copy using the Clone method and show that modifications do not affect the copied array. 
            //int[] arr3 = (int[])arr1.Clone(); // Deep copy
            //arr3[0] = 20; // Modifying arr3
            //Console.WriteLine(arr1[0]); // Output will still be 10, showing that arr1 is not affected by changes to arr3
            //because arr3 is a separate copy of arr1 and does not reference the same memory location.
            #endregion
            #region Problem 3
            // Create a 2D array with student grades (3 students, 3 subjects each).
            //int[,] grades = new int[3, 3];
            //// Take input from the user to fill the array
            //for (int i = 0; i < grades.GetLength(0); i++)
            //{
            //    for (int j = 0; j < grades.GetLength(1); j++)
            //    {
            //        Console.Write($"Enter grade for student {i + 1}, subject {j + 1}: ");
            //        bool flag= int.TryParse(Console.ReadLine(), out grades[i, j]);
            //        if (!flag || grades[i,j]<0)
            //        {
            //            Console.WriteLine("Invalid input. Please enter a valid integer.");
            //            j--; // Decrement j to retry the input for the same subject
            //        }
            //    }
            //}
            //// Print the grades for each student using nested loops.
            //for (int i = 0; i < grades.GetLength(0); i++)
            //{
            //    Console.Write($"Grades for student {i + 1}: ");
            //    for (int j = 0; j < grades.GetLength(1); j++)
            //        Console.Write(grades[i, j] + " ");

            //    Console.WriteLine();
            //}
            //foreach (var item in grades)
            //    Console.WriteLine(item);
            #endregion
            #region Problem 4
            //int[] arr = { 1, 3, 8, 4, 2 };
            //// Demonstrates at least 5 array methods (Sort, Reverse, IndexOf, Copy, Clear).
            //// Sorts the array in ascending order.
            //Array.Sort(arr);
            //foreach (var item in arr)
            //    Console.Write(item + " ");// Output: 1 2 3 4 8
            //Console.WriteLine();
            //// Reverses the array.
            //Array.Reverse(arr);
            //foreach (var item in arr)
            //    Console.Write(item + " ");// Output: 8 4 3 2 1
            //// Finds the index of a specific element (e.g., 3).
            //int index = Array.IndexOf(arr, 3);
            //Console.WriteLine($"\nIndex of 3: {index}"); // Output: Index of 3: 2
            //// Copies the array to a new array.
            //int[] arrCopy = new int[arr.Length];
            //Array.Copy(arr, arrCopy, arr.Length);
            //foreach (var item in arrCopy)
            //    Console.Write(item + " ");// Output: 8 4 3 2 1
            //Console.WriteLine();
            //// Clears the first 3 elements of the original array.
            //Array.Clear(arr, 0, 3);
            //foreach (var item in arr)
            //    Console.Write(item + " ");// Output: 0 0 0 2 1

            #endregion
            #region Problem 5
            //int [] arr = { 1, 3, 8, 4, 2 };
            //// Uses a for loop to print all elements of a 1D array.
            //for (int i = 0; i < arr.Length; i++)
            //     Console.Write(arr[i] + " ");
            //Console.WriteLine();
            //// Uses a foreach loop to print all elements of a 1D array.
            //foreach (var item in arr)
            //    Console.Write(item + " ");
            //Console.WriteLine();
            //// Uses a while loop to print all elements in reverse order.
            //int Num = arr.Length - 1;
            //while (Num >= 0)
            //{
            //    Console.Write(arr[Num] + " ");
            //    Num--;
            //}
            #endregion
            #region Problem 6
            // Repeatedly asks the user for a positive odd number.
            //bool flag;
            //int Num;
            //do
            //{
            //    Console.Write("Enter a positive odd number: ");
            //    flag = int.TryParse(Console.ReadLine(), out Num);
            //}
            //while (!flag || Num <= 0 || Num % 2 == 0);
            #endregion
            #region Problem 7
            // Create a 2D array with fixed values. 
            //int[,] arr = new int[3, 3] 
            //{ 
            // { 1, 2, 3 },
            // { 4, 5, 6 },
            // { 7, 8, 9 } 
            //};
            //// Print the array elements in a matrix format(rows and columns).
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        Console.Write(arr[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region Problem 8
            // Asks the user to enter a month number. 
            //Console.WriteLine("Enter a Month Number ");
            //int Num;
            //bool flag = int.TryParse(Console.ReadLine(), out Num);
            //if (flag && Num > 0 && Num < 13)
            //{
            //    if (Num == 1)
            //        Console.WriteLine("January");
            //    else if (Num == 2)
            //        Console.WriteLine("February");
            //    else if (Num == 3)
            //        Console.WriteLine("March");
            //    else if (Num == 4)
            //        Console.WriteLine("April");
            //    else if (Num == 5)
            //        Console.WriteLine("May");
            //    else if (Num == 6)
            //        Console.WriteLine("June");
            //    else if (Num == 7)
            //        Console.WriteLine("July");
            //    else if (Num == 8)
            //        Console.WriteLine("August");
            //    else if (Num == 9)
            //        Console.WriteLine("September");
            //    else if (Num == 10)
            //        Console.WriteLine("October");
            //    else if (Num == 11)
            //        Console.WriteLine("November");
            //    else
            //        Console.WriteLine("December");
            //} else 
            //    Console.WriteLine("Invalid input. Please enter a number between 1 and 12.");
            //switch (Num)
            //{
            //    case 1:
            //        Console.WriteLine("January");
            //        break;
            //    case 2:
            //        Console.WriteLine("February");
            //        break;
            //    case 3:
            //        Console.WriteLine("March");
            //        break;
            //    case 4:
            //        Console.WriteLine("April");
            //        break;
            //    case 5:
            //        Console.WriteLine("May");
            //        break;
            //    case 6:
            //        Console.WriteLine("June");
            //        break;
            //    case 7:
            //        Console.WriteLine("July");
            //        break;
            //    case 8:
            //        Console.WriteLine("August");
            //        break;
            //    case 9:
            //        Console.WriteLine("September");
            //        break;
            //    case 10:
            //        Console.WriteLine("October");
            //        break;
            //    case 11:
            //        Console.WriteLine("November");
            //        break;
            //    case 12:
            //        Console.WriteLine("December");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid month number.");
            //        break;
            //}
            //Console.WriteLine("Enter a month number (1-12): ");
            //int monthNumber;
            //bool isValid = int.TryParse(Console.ReadLine(), out monthNumber);
            //if (isValid && monthNumber > 0 && monthNumber < 13)
            //{
            //    // Convert the month number to the corresponding enum value
            //    month selectedMonth = (month)monthNumber;
            //    Console.WriteLine($"You selected: {selectedMonth}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid month number. Please enter a number between 1 and 12.");
            //}
            //Console.WriteLine("\nPress any key to exit...");
            //Console.ReadKey();
            #endregion
            #region Problem 9
            //int[] arr = { 1, 3, 8, 4, 2 };
            // Sort an array of integers using Array.Sort(). 
            //Array.Sort(arr);
            // Search for a specific value using Array.IndexOf() and Array.LastIndexOf(). 
            //int searchValue = 8;
            //int firstIndex = Array.IndexOf(arr, searchValue);
            //int lastIndex = Array.LastIndexOf(arr, searchValue);
            //Console.WriteLine(firstIndex); // Output: 2
            //Console.WriteLine(lastIndex); // Output: 2
            // what is the difference between Array.IndexOf() and Array.LastIndexOf()?
            // Array.IndexOf() returns the index of the first occurrence of a specified value in the array,
            // while Array.LastIndexOf() returns the index of the last occurrence of that value.
            #endregion
            #region Problem 10
            // Creates an array of integers. 
            //int [] arr = { 1, 3, 8,56,74,89 };
            ////  Uses a for loop to calculate and print the sum of all elements. 
            //int sum = 0;
            //for (int i = 0; i < arr.Length; i++)
            //    sum += arr[i];
            //Console.WriteLine($"Sum of all elements: {sum}"); // Output: Sum of all elements: 231
            //// Uses a foreach loop to calculate and print the sum of all elements.
            //int sumForeach = 0;
            //foreach (var item in arr)
            //    sumForeach += item;
            //Console.WriteLine($"Sum of all elements using foreach: {sumForeach}"); // Output: Sum of all elements using foreach: 231
            // what is the difference between a for loop and a foreach loop?
            // A for loop iterates over a range of indices, allowing access to the index of each element,
            // while a foreach loop iterates directly over the elements of a collection without exposing the index.

            #endregion
            #endregion
            #region Part02
            #region Problem 2
            // Define an enum called DayOfWeek with values: Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday.
            //DayOfWeek day = DayOfWeek.Friday;
            //Console.WriteLine($"Today is: {day}"); // Output: Today is: Monday
            //Console.WriteLine($"Day number: {(int)day}"); // Output: Day number: 0
            //Console.WriteLine("\nPress any key to exit...");
            //Console.ReadKey();
            #endregion
            #region Problem 3
            //Console.WriteLine("Enter a day number (1-7): ");
            //int dayNumber;
            //bool isValidDay = int.TryParse(Console.ReadLine(), out dayNumber);
            //if (isValidDay && dayNumber > 0 && dayNumber < 8)
            //{
            //    // Convert the day number to the corresponding enum value
            //    DayOfWeek selectedDay = (DayOfWeek)dayNumber;
            //    Console.WriteLine($"You selected: {selectedDay}");
            //}
            //else
            //    Console.WriteLine("Invalid day number. Please enter a number between 1 and 7.");
            //Console.WriteLine("\nPress any key to exit...");
            //Console.ReadKey();
            //Console.WriteLine("Enter a day number (1-7): ");
            //int dayNumber;
            //bool isValidDay = int.TryParse(Console.ReadLine(), out dayNumber);
            //if (isValidDay && dayNumber > 0 && dayNumber < 8)
            //{
            //    // Convert the day number to the corresponding enum value
            //    DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek),dayNumber.ToString());
            //    Console.WriteLine($"You selected: {day}");
            //}
            //else
            //    Console.WriteLine("Invalid day number. Please enter a number between 1 and 7.");
            //Console.writeline("\npress any key to exit...");
            //Console.readkey();
            #endregion
            #endregion


        }


    }
}

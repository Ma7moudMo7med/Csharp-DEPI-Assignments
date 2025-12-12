using Day08.Interface;
using Day08.Part02;
using System;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;


namespace Day08
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            #region Task07
            #region problem06
            //Rectangle rectangle = new Rectangle();
            //  rectangle.Width = 5;
            //  rectangle.Height = 10;
            //  double area = rectangle.Area;
            //  Console.WriteLine($"Area of Rectangle: {area}");
            //  rectangle.Draw(); 
            #endregion
            #region Problem07
            //Circle circle = new Circle();
            //circle.Radius = 7;
            //double area = circle.Area;
            //Console.WriteLine($"Area of Circle: {area}");
            //circle.Draw();
            //IShape shape = circle;
            //shape.PrinttDetals(); 
            #endregion
            #region Problem08
            //Car car = new Car();
            //car.Model = "Toyota";
            //IMovable movable = car;
            //movable.Move(); 
            #endregion
            #region Problem09
            //File file = new File();
            //file.FileName = "example.txt";
            //IReadable readable = file;
            //readable.Read();
            //IWritable writable = file;
            //writable.Write();
            #endregion
            #region Problem10
            //Rect rect = new Rect();
            //rect.Dim01 = 5;
            //rect.Dim02 = 10;
            //rect.Draw();
            //double area = rect.CalculateArea();
            //Console.WriteLine($"Area of Rectangle: {area}");

            // ----------------------------------------------------------------------

            //Shape shape = new Rect()
            //{
            //    Dim01 = 7,
            //    Dim02 = 8
            //};
            //shape.Draw();
            //double area1 = shape.CalculateArea();
            //Console.WriteLine($"Area of Rectangle: {area1}");

            #endregion
            #endregion
            #region Part01
            #region problem01
            //Car1 car = new Car1();
            //car.StartEngine();
            //car.StopEngine();
            //Bike bike = new Bike();
            //bike.StartEngine();
            //bike.StopEngine(); 
            #endregion
            #region Problem02
            //// usng abstract class
            //Shape2 rect = new Abstract.Rectangle()
            //{
            //    Width = 5,
            //    Height = 10
            //};
            //rect.Display();
            //Shape2 circle = new Abstract.Circle()
            //{
            //    Radius = 7
            //};
            //circle.Display();

            //// using interface
            //IShape2 rect2 = new Rectangle2()
            //{
            //    Width = 5,
            //    Height = 10
            //};
            //rect2.Display();
            //IShape2 circle2 = new Circle2()
            //{
            //    Radius = 7
            //};
            //circle2.Display(); 
            #endregion
            #region Problem03
            //Product[] products = new Product[]
            //{
            //    new Product{Id=1,Name="Product A",Price=10.5},
            //    new Product{Id=2,Name="Product B",Price=7.8},
            //    new Product{Id=3,Name="Product C",Price=12.3}
            //};
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product);
            //}
            //Array.Sort(products);
            //Console.WriteLine("After Sorting:");
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product);
            //} 
            #endregion
            #region Problem04
            //Student student1 = new Student(1, "Alice", 85.5);
            //Student student2 = new Student(2,"Ahmed", 90.5);
            //Console.WriteLine(student1);
            //Console.WriteLine(student2);
            //// Shallow Copy
            //// copy reference only not create new object
            //student2 = student1;
            //Console.WriteLine("After Shallow Copy:");
            //Console.WriteLine(student2); // same as student1  {Id: 1, Name: Alice, Grade: 85.5}
            //Console.WriteLine(student1.GetHashCode());// same hash code
            //Console.WriteLine(student2.GetHashCode());// same hash code
            //// Deep Copy
            //// create new object and copy values
            //student2 = new Student(student1);
            //Console.WriteLine("After Deep Copy:");
            //Console.WriteLine(student2); // same as student1  {Id: 1, Name: Alice, Grade: 85.5}
            //Console.WriteLine(student1.GetHashCode());// different hash code
            //Console.WriteLine(student2.GetHashCode());// different hash code 
            #endregion
            #region Problem05
            //Robot robot = new Robot();
            //robot.Walk(); // Calls the class method
            //IWalkable walkable = robot;
            //walkable.Walk(); // Calls the interface method 
            #endregion
            #region Problem06
            //Account account = new Account();
            //account.AcountId = 1;
            //account.AccountHolder = "John Doe";
            //account.Balance = 1000.50;
            ////account.Balance = -500; // Should not change the balance
            //Console.WriteLine(account); 
            #endregion
            #region Problem07
            //ILogger logger = new ConsoleLogger();
            //   logger.Log("This is a log message.");
            //ILogger defaultLogger = new DefaultLogger();
            //   defaultLogger.Log("This is a default log message."); 
            #endregion
            #region Problem08
            //Book book1 = new Book("1984", "George Orwell");
            //Book book2 = new Book();
            //Book book3 = new Book("To Kill a Mockingbird");
            //   Console.WriteLine(book1);
            //   Console.WriteLine(book2);
            //   Console.WriteLine(book3); 
            #endregion

            #endregion
            #region Part02
            #region Problem01
            //SquareSeries squareSeries = new SquareSeries();
            //PrintTenShapes(squareSeries);
            //CircleSeries circleSeries = new CircleSeries();
            //PrintTenShapes(circleSeries);  
            #endregion
            #region Problem02
            //Shape3[] shapes = new Shape3[]
            //{
            //    new Circle3(5),
            //    new Rectangle3(4,6),
            //    new Square3(4),
            //    new Circle3(3),
            //    new Rectangle3(2,8),
            //    new Square3(5)
            //};
            //Console.WriteLine("Before Sorting:");
            //foreach (var shape in shapes)
            //{
            //    //Console.WriteLine($"{shape.Name} with Area: {shape.Area}");
            //    Console.WriteLine(shape);
            //}
            //Array.Sort(shapes);
            //Console.WriteLine("After Sorting:");
            //foreach (var shape in shapes)
            //{
            //    //Console.WriteLine($"{shape.Name} with Area: {shape.Area}");
            //    Console.WriteLine(shape);
            //} 
            #endregion
            #region Problem03
            //GeometricShape[] shapes = new GeometricShape[]
            //{
            //    new Triangle(){ Dimension1=5, Dimension2=10},
            //    new Rectang(){ Dimension1=4, Dimension2=6},
            //    new Triangle(){ Dimension1=3, Dimension2=8},
            //    new Rectang(){ Dimension1=7, Dimension2=2}
            //};
            //shapes[0].CalculateArea();
            //shapes[1].CalculateArea();
            //shapes[2].CalculateArea();
            //shapes[3].CalculateArea();
            //foreach (var shape in shapes)
            //{
            //    Console.WriteLine(shape);
            //}
            // ----------------------------------------------------------------------------------------------
            //GeometricShape shape = new Triangle();
            //shape.Dimension1 = 5;
            //shape.Dimension2 = 10;
            //shape.CalculateArea();
            //Console.WriteLine(shape);
            //shape = new Rectang();
            //shape.Dimension1 = 4;
            //shape.Dimension2 = 6;
            //shape.CalculateArea();
            //Console.WriteLine(shape); 
            #endregion
            #region Problem04
            //GeometricShape[] shapes = new GeometricShape[]
            //{
            //    new Triangle(){ Dimension1=5, Dimension2=10},
            //    new Rectang(){ Dimension1=4, Dimension2=6},
            //    new Triangle(){ Dimension1=3, Dimension2=8},
            //    new Rectang(){ Dimension1=7, Dimension2=2}
            //};
            //double[] areas = new double[shapes.Length];
            //for (int i = 0; i < shapes.Length; i++)
            //{
            //    areas[i] = shapes[i].CalculateArea();
            //}
            //Console.WriteLine("Unsorted Areas:");
            //foreach (var area in areas)
            //{
            //    Console.WriteLine(area);
            //}
            //SelectionSort(areas);
            //Console.WriteLine("Sorted Areas:");
            //foreach (var area in areas) {
            //    Console.WriteLine(area);
            //} 
            #endregion
            #region Problem05
            //ShapeFactory shapeFactory = new ShapeFactory();
            //shapeFactory.CreateShape("triangle", 5, 10);
            //shapeFactory.CreateShape("rectangle", 4, 6);
            //Console.WriteLine(shapeFactory); 
            #endregion
            #endregion

        }
        #region SortingMethod
        public static void SelectionSort(double[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                // Swap the found minimum element with the first element
                double temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }
        }
        #endregion
        #region PrintTenShapesMethod
        public static void PrintTenShapes(IShapeSeries shapeSeries)
        {
            for (int i = 0; i < 10; i++)
            {
                shapeSeries.GetNextArea();
            }
            shapeSeries.ResetSeries();
        }
        #endregion
    }
}

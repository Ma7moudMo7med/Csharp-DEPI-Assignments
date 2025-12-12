using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day07
{
    internal class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public Car()
        {
            Id = 0;
            Brand = string.Empty;
            Price = 0.0m;
        }
        public Car(int _Id)
        {
            Id = _Id;
            Brand = string.Empty;
            Price = 0.0m;
        }
        public Car(int _Id,string _Brand)
        {
            Id = _Id;
            Brand = _Brand;
            Price = 0.0m;
        }
        public Car(int _Id, string _Brand, decimal _Price)
        {
            Id = _Id;
            Brand = _Brand;
            Price = _Price;
        }
        /*
         Other Solve
        // create  general constructor 
        1. public Car(int id, string brand, decimal price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }
        // create  constructors changing number of parameters
        // Constructor with two parameters (Id, Brand). 
        2. public Car(int id, string brand) : this(id, brand, 0.0m) { }
        // Constructor with one parameter (Id).
        3. public Car(int id) : this(id, string.Empty, 0.0m) { }
        // Default constructor with no parameters.
        4. public Car() : this(0, string.Empty, 0.0m) { }
         */
        public override string ToString()
        {
            return $"Id: {Id}, Brand: {Brand}, Price: {Price:C}";
        }

    }
    
}

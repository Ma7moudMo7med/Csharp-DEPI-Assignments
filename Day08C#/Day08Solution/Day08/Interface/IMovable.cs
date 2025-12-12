using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Interface
{
    internal interface IMovable
    {
        void Move();
    }
    class Car : IMovable
    {
        public string Model { get; set; }
        public void Move()
        {
            Console.WriteLine($"{Model} is moving...");
        }
    }
}

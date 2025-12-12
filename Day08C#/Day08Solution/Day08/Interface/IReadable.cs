using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Interface
{
    internal interface IReadable
    {
       void Read();
    }
    internal interface IWritable
    {
        void Write();
    }

    public class File : IReadable, IWritable
    {
        public string FileName { get; set; }
        public void Read()
        {
            Console.WriteLine($"Reading from file: {FileName}");
        }

        public void Write()
        {
            Console.WriteLine($"Writing to file: {FileName}");
        }
    }
}

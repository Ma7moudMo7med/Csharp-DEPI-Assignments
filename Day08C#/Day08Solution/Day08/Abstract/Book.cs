using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Abstract
{
    internal class Book
    {
        public string title { get; set; }
        public string author { get; set; }

        public Book() : this("Unknown Title" , "Unknown Author") { }

        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
        }
        public Book(string title) : this(title, "Unknown Author") { }
      






        public override string ToString()
        {
            return $"Title: {title}, Author: {author}";
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcore_ass1.DBcontext
{
    internal class Book
    {
        public int BookID { get; set; }

        public string? Title { get; set; }

        public string? ISBN { get; set; }

        public decimal Price { get; set; }

        public int NumberOfPages { get; set; }

        public int PublicationYear { get; set; }

        public bool IsInStock { get; set; }
       public Author? Authorid { get; set; }
        public Category? Categoryid { get; set; }
    }
}

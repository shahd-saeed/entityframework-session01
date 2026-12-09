using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcore_ass1.DBcontext
{
    internal class Author
    {
        public int AuthorID { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string ?Biography { get; set; }

        public DateTime DateOfBirth { get; set; }




    }
}

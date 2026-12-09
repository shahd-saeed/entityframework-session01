using efcore_ass1.DBcontext;
using Microsoft.EntityFrameworkCore;

namespace efcore_ass1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var DB1 = new Bookstore_DBcontext();


        }
    }
}

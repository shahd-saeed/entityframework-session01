
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcore_ass1.DBcontext
{
    internal class Bookstore_DBcontext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Bookstore;Trusted_Connection=True; trustServerCertificate=true");
        }
        DbSet<Book> Books { get; set; }
        DbSet<Author> Authers { get; set; }
        DbSet<Category> Categories { get; set; }    


    }
}

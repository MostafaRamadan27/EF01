using Microsoft.EntityFrameworkCore;

namespace EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using AppDbContext context = new ();

            context.Database.MigrateAsync ();
        }
    }
}

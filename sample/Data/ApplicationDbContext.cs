using Microsoft.EntityFrameworkCore;
using sample.Models;

namespace sample.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base (options)
            { 

        
        }
         public DbSet<Category> Categoryies { get; set; }
    }
}

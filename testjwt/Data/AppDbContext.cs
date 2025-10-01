using Microsoft.EntityFrameworkCore;
using testjwt.Model;

namespace testjwt.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<User> Users { get; set; }
    }
}

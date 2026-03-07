using Microsoft.EntityFrameworkCore;
using pagination.Models;

namespace pagination.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<CollegeMaster> CollegeMaster { get; set; }
    }
}
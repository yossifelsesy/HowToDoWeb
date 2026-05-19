using Microsoft.EntityFrameworkCore;
using HowToDoWeb.Models;

namespace HowToDoWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Code First Approach: These DBSets will generate the database tables
        public DbSet<Tutorial> Tutorials { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
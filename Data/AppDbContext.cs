using Hospital.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
    }
}
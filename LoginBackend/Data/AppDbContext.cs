
using Microsoft.EntityFrameworkCore;
using LoginBackend.Models;

namespace LoginBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
    }
}

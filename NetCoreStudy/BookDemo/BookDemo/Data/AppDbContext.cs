using BookDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace BookDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;

        public DbSet<Book> Books { get; set; } = null!;

        public DbSet<OperationLog> OperationLogs { get; set; } = null!;
    }
}
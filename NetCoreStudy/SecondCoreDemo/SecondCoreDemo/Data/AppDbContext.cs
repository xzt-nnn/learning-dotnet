using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Models;

namespace SecondCoreDemo.Data
{
    public class AppDbContext : DbContext
    {
        // 构造函数，接收配置
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }

        public DbSet<User> Users { get; set; }


        // FluentAPI 全部写在这里
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

    }
}

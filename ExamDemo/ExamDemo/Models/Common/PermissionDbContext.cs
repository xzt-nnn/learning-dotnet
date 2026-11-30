// 文件路径：/Models/Entity/PermissionDbContext.cs
using System.Data.Entity;

namespace ExamDemo.Models.Entity
{
    /// <summary>
    /// EF 数据上下文。
    /// 表结构由 SQL 脚本维护，此处只做映射，不需要映射全部 8 张表，
    /// 只映射当前代码用到的实体即可，后续新增模块再补 DbSet。
    /// </summary>
    public class PermissionDbContext : DbContext
    {
        static PermissionDbContext()
        {
            // 禁止 EF 建库 / 迁移 / 校验表结构，避免干扰脚本维护的库
            Database.SetInitializer<PermissionDbContext>(null);
        }

        // 名称必须与 Web.config 中 connectionStrings 的 name 完全一致
        public PermissionDbContext() : base("name=ExamDemo")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<OperationLog> OperationLogs { get; set; }

        public DbSet<Module> Modules { get; set; }
        public DbSet<RoleModule> RoleModules { get; set; }
        public DbSet<ModuleLink> ModuleLinks { get; set; }

        public DbSet<Link> Links { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //User实体映射到数据库表Users，主键是id
            modelBuilder.Entity<User>().ToTable("Users").HasKey(u => u.Id);
            //非空、最长50
            modelBuilder.Entity<User>().Property(u => u.UserName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.Password).IsRequired().HasMaxLength(256);
            modelBuilder.Entity<User>().Property(u => u.Remark).HasMaxLength(500);

            //Role实体映射到数据库表Roles
            modelBuilder.Entity<Role>().ToTable("Roles").HasKey(r => r.Id);
            modelBuilder.Entity<Role>().Property(r => r.RoleName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Role>().Property(r => r.RoleCode).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Role>().Property(r => r.Remark).HasMaxLength(500);

            //UserRole实体映射到数据库表UserRole
            modelBuilder.Entity<UserRole>().ToTable("UserRole").HasKey(ur => ur.Id);
            //外键UserId
            modelBuilder.Entity<UserRole>()
                .HasRequired(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
            modelBuilder.Entity<UserRole>()
                .HasRequired(ur => ur.Role).WithMany().HasForeignKey(ur => ur.RoleId);

            modelBuilder.Entity<OperationLog>().ToTable("OperationLog").HasKey(l => l.Id);
            modelBuilder.Entity<OperationLog>().Property(l => l.UserName).HasMaxLength(50);
            modelBuilder.Entity<OperationLog>().Property(l => l.RequestUrl).HasMaxLength(500);
            modelBuilder.Entity<OperationLog>().Property(l => l.ClientIp).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<OperationLog>().Property(l => l.LogContent).IsRequired().HasMaxLength(2000);
            modelBuilder.Entity<OperationLog>().Property(l => l.Result).IsRequired().HasMaxLength(20);

            // Module 实体映射到 Modules 表
            modelBuilder.Entity<Module>().ToTable("Modules").HasKey(m => m.Id);
            modelBuilder.Entity<Module>().Property(m => m.ModuleName)
                .IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Module>().Property(m => m.Remark).HasMaxLength(500);

            // OnModelCreating 末尾（ModuleLink 映射之后）
            modelBuilder.Entity<Link>().ToTable("Links").HasKey(l => l.Id);
            modelBuilder.Entity<Link>().Property(l => l.LinkName).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Link>().Property(l => l.LinkCode).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Link>().Property(l => l.Url).IsRequired().HasMaxLength(1000);


            // RoleModule 实体映射到 RoleModule 表
            modelBuilder.Entity<RoleModule>().ToTable("RoleModule").HasKey(rm => rm.Id);

            // ModuleLink 实体映射到 ModuleLink 表
            modelBuilder.Entity<ModuleLink>().ToTable("ModuleLink").HasKey(ml => ml.Id);

        }
    }
}
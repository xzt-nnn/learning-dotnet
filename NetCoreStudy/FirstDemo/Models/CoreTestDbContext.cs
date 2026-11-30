using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FirstDemo.Models;

public partial class CoreTestDbContext : DbContext
{
    public CoreTestDbContext()
    {
    }

    public CoreTestDbContext(DbContextOptions<CoreTestDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 如果DI没有传入options，才走这里（一般开发web项目不用）
        if (!optionsBuilder.IsConfigured)
        {
            // 这里只保留给控制台直接new的时候用
        }
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC07DA2DD8AE");

            entity.ToTable("Student");

            entity.Property(e => e.Name).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

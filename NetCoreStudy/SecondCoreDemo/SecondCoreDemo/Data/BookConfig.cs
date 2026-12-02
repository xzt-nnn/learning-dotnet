using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecondCoreDemo.Models;

namespace SecondCoreDemo.Data
{
    public class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> modelBuilder)
        {
            modelBuilder.HasKey(b => b.Id);

            modelBuilder.Property(b => b.BookName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Property(b => b.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId);

            modelBuilder.HasIndex(b => b.BookName)
                .IsUnique();
        }
    }
}

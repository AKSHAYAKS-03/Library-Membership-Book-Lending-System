using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;

namespace DataAccessLayer.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");

        builder.HasKey(x => x.BookId);

        builder.Property(x => x.BookId).HasColumnName("book_id");

        builder.Property(x => x.CategoryId).HasColumnName("category_id");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("title");

        builder.Property(x => x.Author)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("author");

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .HasColumnName("description");

        builder.Property(x => x.DateCreated)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("date_created");

        builder.HasIndex(x => x.Title);
        builder.HasIndex(x => x.Author);
        builder.HasIndex(x => x.CategoryId);

        builder.HasMany(x => x.BookCopies)
            .WithOne(x => x.Book)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Borrowings)
            .WithOne(x => x.Book)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

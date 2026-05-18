using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;

namespace DataAccessLayer.Configurations;

public class BookCategoryConfiguration : IEntityTypeConfiguration<BookCategory>
{
    public void Configure(EntityTypeBuilder<BookCategory> builder)
    {
        builder.ToTable("book_categories");

        builder.HasKey(x => x.CategoryId);

        builder.Property(x => x.CategoryId).HasColumnName("category_id");

        builder.Property(x => x.CategoryName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("category_name");

        builder.HasIndex(x => x.CategoryName).IsUnique();

        builder.HasMany(x => x.Books)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new BookCategory { CategoryId = 1, CategoryName = "Fiction" },
            new BookCategory { CategoryId = 2, CategoryName = "Non-Fiction" },
            new BookCategory { CategoryId = 3, CategoryName = "Science" },
            new BookCategory { CategoryId = 4, CategoryName = "Technology" },
            new BookCategory { CategoryId = 5, CategoryName = "History" },
            new BookCategory { CategoryId = 6, CategoryName = "Children" },
            new BookCategory { CategoryId = 7, CategoryName = "Biography" },
            new BookCategory { CategoryId = 8, CategoryName = "Mystery" },
            new BookCategory { CategoryId = 9, CategoryName = "Fantasy" },
            new BookCategory { CategoryId = 10, CategoryName = "Poetry" },
            new BookCategory { CategoryId = 11, CategoryName = "Self-Help" }
        );
    }
}

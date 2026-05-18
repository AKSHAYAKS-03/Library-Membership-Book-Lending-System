using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;
using Models.Enums;

namespace DataAccessLayer.Configurations;

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.ToTable("book_copies");

        builder.HasKey(x => x.CopyId);

        builder.Property(x => x.CopyId).HasColumnName("copy_id");

        builder.Property(x => x.BookId).HasColumnName("book_id");

        builder.Property(x => x.CopyStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(CopyStatus.Available)
            .HasColumnName("copy_status");

        builder.Property(x => x.DateAdded)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("date_added");

        builder.HasIndex(x => x.BookId);
        builder.HasIndex(x => x.CopyStatus);

        builder.HasMany(x => x.Borrowings)
            .WithOne(x => x.BookCopy)
            .HasForeignKey(x => x.CopyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

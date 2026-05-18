using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;
using Models.Enums;

namespace DataAccessLayer.Configurations;

public class BorrowingConfiguration : IEntityTypeConfiguration<Borrowing>
{
    public void Configure(EntityTypeBuilder<Borrowing> builder)
    {
        builder.ToTable("borrowings");

        builder.HasKey(x => x.BorrowId);

        builder.Property(x => x.BorrowId).HasColumnName("borrow_id");

        builder.Property(x => x.MemberId).HasColumnName("member_id");

        builder.Property(x => x.BookId).HasColumnName("book_id");

        builder.Property(x => x.CopyId).HasColumnName("copy_id");

        builder.Property(x => x.BorrowedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("borrowed_date");

        builder.Property(x => x.DueDate)
            .IsRequired()
            .HasColumnName("due_date");

        builder.Property(x => x.ReturnDate)
            .HasColumnName("return_date");

        builder.Property(x => x.BorrowingStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(BorrowingStatus.Active)
            .HasColumnName("borrowing_status");

        builder.HasIndex(x => x.MemberId);
        builder.HasIndex(x => x.BookId);
        builder.HasIndex(x => x.CopyId);
        builder.HasIndex(x => x.BorrowingStatus);

        builder.HasOne(x => x.FinePayment)
            .WithOne(x => x.Borrowing)
            .HasForeignKey<FinePayment>(x => x.BorrowId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

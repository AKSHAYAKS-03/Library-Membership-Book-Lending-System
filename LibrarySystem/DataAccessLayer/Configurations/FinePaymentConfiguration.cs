using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;
using Models.Enums;

namespace DataAccessLayer.Configurations;

public class FinePaymentConfiguration : IEntityTypeConfiguration<FinePayment>
{
    public void Configure(EntityTypeBuilder<FinePayment> builder)
    {
        builder.ToTable("fine_payments");

        builder.HasKey(x => x.FineId);

        builder.Property(x => x.FineId).HasColumnName("fine_id");

        builder.Property(x => x.BorrowId).HasColumnName("borrow_id");

        builder.Property(x => x.MemberId).HasColumnName("member_id");

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasColumnName("amount");

        builder.Property(x => x.PaidStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(PaymentStatus.Unpaid)
            .HasColumnName("paid_status");

        builder.Property(x => x.DateCreated)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("date_created");

        builder.Property(x => x.DatePaid)
            .HasColumnName("date_paid");

        builder.HasIndex(x => x.MemberId);
        builder.HasIndex(x => x.PaidStatus);
        builder.HasIndex(x => x.BorrowId).IsUnique();
    }
}

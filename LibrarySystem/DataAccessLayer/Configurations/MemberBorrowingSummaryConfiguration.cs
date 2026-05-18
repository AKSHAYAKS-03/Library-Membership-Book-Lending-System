using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations;

public class MemberBorrowingSummaryConfiguration : IEntityTypeConfiguration<MemberBorrowingSummary>
{
    public void Configure(EntityTypeBuilder<MemberBorrowingSummary> builder)
    {
        builder.HasNoKey();
        builder.ToView(null);

        builder.Property(x => x.MemberId).HasColumnName("member_id");
        builder.Property(x => x.ActiveBorrowings).HasColumnName("active_borrowings");
        builder.Property(x => x.ReturnedBorrowings).HasColumnName("returned_borrowings");
        builder.Property(x => x.TotalFine).HasColumnName("total_fine");
    }
}

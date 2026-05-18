using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations;

public class MemberFineSummaryConfiguration : IEntityTypeConfiguration<MemberFineSummary>
{
    public void Configure(EntityTypeBuilder<MemberFineSummary> builder)
    {
        builder.HasNoKey();
        builder.ToView(null);

        builder.Property(x => x.MemberId).HasColumnName("member_id");
        builder.Property(x => x.TotalUnpaidFine).HasColumnName("total_unpaid_fine");
    }
}

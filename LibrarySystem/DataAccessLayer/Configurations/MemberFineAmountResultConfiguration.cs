using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations;

public class MemberFineAmountResultConfiguration : IEntityTypeConfiguration<MemberFineAmountResult>
{
    public void Configure(EntityTypeBuilder<MemberFineAmountResult> builder)
    {
        builder.HasNoKey();
        builder.ToView(null);

        builder.Property(x => x.TotalUnpaidFine).HasColumnName("total_unpaid_fine");
    }
}

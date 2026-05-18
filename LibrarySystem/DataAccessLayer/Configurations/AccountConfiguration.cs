using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;
using Models.Enums;

namespace DataAccessLayer.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    //fluent APIs
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(x => x.AccountId);

        builder.Property(x => x.AccountId).HasColumnName("account_id");

        builder.Property(x => x.MemberId).HasColumnName("member_id");

        builder.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("username");

        builder.Property(x => x.Password)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("password");

        builder.Property(x => x.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasColumnName("role");

        builder.HasIndex(x => x.Username).IsUnique();
        builder.HasIndex(x => x.MemberId).IsUnique();

        builder.HasData(
            new Account
            {
                AccountId = 1,
                Username = "admin",
                Password = "admin123", 
                Role = UserRole.Admin
            }
        );
    }
}

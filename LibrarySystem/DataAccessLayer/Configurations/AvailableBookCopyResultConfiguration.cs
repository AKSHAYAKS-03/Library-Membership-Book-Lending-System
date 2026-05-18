using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations;

public class AvailableBookCopyResultConfiguration : IEntityTypeConfiguration<AvailableBookCopyResult>
{
    public void Configure(EntityTypeBuilder<AvailableBookCopyResult> builder)
    {
        builder.HasNoKey();  // No primary key
        builder.ToView(null); // No table name just a view - querymodel
        builder.Property(x => x.CopyId).HasColumnName("copy_id");
        builder.Property(x => x.BookId).HasColumnName("book_id");
        builder.Property(x => x.Title).HasColumnName("title");
        builder.Property(x => x.Author).HasColumnName("author");
        builder.Property(x => x.CategoryId).HasColumnName("category_id");
        builder.Property(x => x.CategoryName).HasColumnName("category_name");
        builder.Property(x => x.CopyStatus).HasColumnName("copy_status");
        builder.Property(x => x.DateAdded).HasColumnName("date_added");
    }
}

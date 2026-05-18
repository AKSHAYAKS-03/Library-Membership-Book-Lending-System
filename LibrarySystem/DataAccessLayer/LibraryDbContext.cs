
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) //database configuration
    {
    }

    public DbSet<Member> Members => Set<Member>();

    public DbSet<BookCategory> BookCategories => Set<BookCategory>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<BookCopy> BookCopies => Set<BookCopy>();

    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    public DbSet<FinePayment> FinePayments => Set<FinePayment>();

    public DbSet<Account> Accounts => Set<Account>();

        //query models
    public DbSet<MemberFineSummary> MemberFineSummaries => Set<MemberFineSummary>();

    public DbSet<MemberFineAmountResult> MemberFineAmountResults => Set<MemberFineAmountResult>();

    public DbSet<AvailableBookCopyResult> AvailableBookCopyResults => Set<AvailableBookCopyResult>();

    public DbSet<MemberBorrowingSummary> MemberBorrowingSummaries => Set<MemberBorrowingSummary>();



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);  //This line automatically finds and applies all the configuration classes present in the same project/assembly.
        base.OnModelCreating(modelBuilder);
    }
}


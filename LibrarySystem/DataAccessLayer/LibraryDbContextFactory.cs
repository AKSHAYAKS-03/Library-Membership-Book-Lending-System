using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer;

//Helper class used only during migration/design time.
public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext> //tells how to create the DbContext during migration time
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("LIBRARY_DB_CONNECTION");
        var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();
        optionsBuilder.UseNpgsql(connectionString); //PostgreSQL provider

        return new LibraryDbContext(optionsBuilder.Options);
    }
}

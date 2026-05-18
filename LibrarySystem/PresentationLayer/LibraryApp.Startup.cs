using BusinessLayer.Interfaces;
using BusinessLayer.Services;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models.Entities;
using Models.Enums;

// Startup entry point for the console app.
internal static partial class LibraryApp
{
    public static async Task RunAsync(string[] args)
    {
        // Registering the services for dependency injection.
        var services = new ServiceCollection();

        string connectionString;
        try
        {
            connectionString = Environment.GetEnvironmentVariable("LIBRARY_DB_CONNECTION") ?? "Host=localhost;Port=5432;Database=library_system;Username=postgres;Password=12345";
        }
        catch (InvalidOperationException ex)
        {
            PrintError(ex.Message);
            return;
        }

        // Register the DbContext so EF Core can create database sessions.
        services.AddDbContext<LibraryDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Register business-layer services for dependency injection.
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IFineService, FineService>();
        services.AddScoped<IBorrowingService, BorrowingService>();
        services.AddScoped<IReportService, ReportService>();

        // Build the provider once so the app can resolve dependencies.
        var serviceProvider = services.BuildServiceProvider();

        // One scope keeps the app's DbContext and services alive together ( multiple dbcontext instances are not needed).
        using var scope = serviceProvider.CreateScope();

        //get the services
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        var memberService = scope.ServiceProvider.GetRequiredService<IMemberService>();
        var bookService = scope.ServiceProvider.GetRequiredService<IBookService>();
        var borrowingService = scope.ServiceProvider.GetRequiredService<IBorrowingService>();
        var fineService = scope.ServiceProvider.GetRequiredService<IFineService>();
        var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();

        var startupGuideShown = false;

        while (true)
        {
            PrintHeader("Community Library Membership & Book Lending System");
            if (!startupGuideShown)
            {
                ShowSystemGuide();
                startupGuideShown = true;
            }
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register as New Member");
            Console.WriteLine("3. Exit");
            Console.Write("Enter choice: ");
            var mainChoice = Console.ReadLine();

            if (mainChoice == "3" || mainChoice?.ToLower() == "exit") break;

            if (mainChoice == "2")
            {
                await HandleRegister(authService);
                continue;
            }

            if (mainChoice != "1") continue;

            Console.WriteLine("\n--- Login ---");
            var username = ReadRequiredString("Username: ");
            var password = ReadRequiredString("Password: ");

            Account? account;
            try
            {
                // LoginService returns null for invalid credentials.
                account = await authService.Login(username, password);
            }
            catch (InvalidOperationException ex)
            {
                PrintFriendlyException(ex);
                Pause();
                continue;
            }
            catch (Exception ex)
            {
                PrintError($"Login failed: {ex.Message}");
                Pause();
                continue;
            }

            if (account is null)
            {
                PrintError("Invalid username or password.");
                Pause();
                continue;
            }

            PrintSuccess($"Welcome, {account.Username}!");
            Pause();

            if (account.Role == UserRole.Admin)
            {
                await RunAdminMenu(authService, memberService, bookService, borrowingService, fineService, reportService);
            }
            else if (account.Role == UserRole.Member)
            {
                await RunMemberMenu(account, memberService, bookService, borrowingService, fineService, reportService);
            }
            else
            {
                PrintError("Unknown role.");
                Pause();
            }
        }
    }
}

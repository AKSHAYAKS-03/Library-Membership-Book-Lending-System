using BusinessLayer.Interfaces;
using BusinessLayer.Services;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models.Entities;
using Models.Enums;

//partial class with startup logic 
internal static partial class LibraryApp
{
    //async method 
    public static async Task RunAsync(string[] args) 
    {
        var services = new ServiceCollection(); // create a service collection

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

        //to connect to the database
        services.AddDbContext<LibraryDbContext>(options =>
            options.UseNpgsql(connectionString));


        //registering services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IFineService, FineService>();
        services.AddScoped<IBorrowingService, BorrowingService>();
        services.AddScoped<IReportService, ReportService>();

        //build the service provider
        var serviceProvider = services.BuildServiceProvider();

        //create a scope
        // One object per request/scope
        // Without scoped: multiple DbContexts created at the same time which is not thread-safe   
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

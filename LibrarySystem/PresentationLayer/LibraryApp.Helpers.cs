using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

internal static partial class LibraryApp
{
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    static void PrintMember(Member? member)
    {
        if (member is null)
        {
            Console.WriteLine("Member not found.");
        }
        else
        {
            Console.WriteLine($"ID: {member.MemberId}");
            Console.WriteLine($"Name: {member.MemberName}");
            Console.WriteLine($"Email: {member.Email}");
            Console.WriteLine($"Phone: {member.PhoneNumber}");
            Console.WriteLine($"Type: {member.MembershipType}");
            Console.WriteLine($"Status: {member.MembershipStatus}");
            Console.WriteLine($"Joined: {member.DateCreated:d}");
        }
    }

    static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            // Keep asking until the user enters something useful.
            Console.WriteLine("Error: This field is required and cannot be empty.");
        }
    }
    static string ReadName(string prompt)
    {
        while (true)
        {
            var name = ReadRequiredString(prompt);
            // Simple name validation for cleaner member data.
            if (System.Text.RegularExpressions.Regex.IsMatch(name, @"^[A-Za-z\s]+$"))
                return name;
            Console.WriteLine("Error: Please enter a valid name (letters only).");
        }
    }

    static string ReadEmail(string prompt)
    {
        while (true)
        {
            var email = ReadRequiredString(prompt);
            if (email.Contains("@") && email.Contains("."))
                return email;
            Console.WriteLine("Error: Please enter a valid email address (e.g., name@example.com).");
        }
    }

    static string ReadPhone(string prompt)
    {
        while (true)
        {
            var phone = ReadRequiredString(prompt);
            // Indian mobile numbers start with 6-9 and have 10 digits.
            if (System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
                return phone;
            Console.WriteLine("Error: Please enter a valid 10-digit Indian mobile number starting with 6-9.");
        }
    }

    static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($" {title.ToUpper().PadLeft((50 + title.Length) / 2).PadRight(50)} ");
        Console.WriteLine(new string('=', 50));
        Console.ResetColor();
    }

    static void PrintDivider()
    {
        Console.WriteLine(new string('-', 50));
    }

    static void PrintSystemMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[SYSTEM] {message}");
        Console.ResetColor();
    }

    static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[SUCCESS] {message}");
        Console.ResetColor();
    }

    static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ResetColor();
    }

    static void PrintFriendlyException(Exception ex)
    {
        // Converting service exceptions into user-friendly messages.
        switch (ex)
        {
            case DuplicateBorrowingException duplicateBorrowing:
                PrintError($"Borrowing blocked: {duplicateBorrowing.Message}");
                break;
            case FineLimitException fineLimit:
                PrintError($"Fine restriction: {fineLimit.Message}");
                Console.WriteLine("Action Required: Clear unpaid dues before borrowing again.");
                break;
            case BorrowingException borrowing:
                PrintError($"Borrowing rule: {borrowing.Message}");
                break;
            case BookNotFoundException bookNotFound:
                PrintError($"Book issue: {bookNotFound.Message}");
                break;
            case InvalidMemberException invalidMember:
                PrintError($"Member issue: {invalidMember.Message}");
                break;
            case ArgumentException argument:
                PrintError(argument.Message);
                break;
            case InvalidOperationException invalidOperation:
                PrintError(invalidOperation.Message);
                break;
            case DbUpdateException dbUpdate:
                PrintError($"Database save failed: {dbUpdate.InnerException?.Message ?? dbUpdate.Message}");
                break;
            default:
                PrintError($"System error: {ex.Message}");
                break;
        }
    }

    static void ShowSystemGuide()
    {
        PrintHeader("Things To Know");
        // Show the key borrowing rules before the user starts using the system.
        Console.WriteLine("Members:");
        Console.WriteLine("- Basic: 2 books for 7 days");
        Console.WriteLine("- Student: 3 books for 10 days");
        Console.WriteLine("- Premium: 5 books for 15 days");
        Console.WriteLine("- Late returns generate a fine of ₹10 per day");
        Console.WriteLine("- Unpaid fines above ₹500 block new borrowing");
        PrintDivider();
        Console.WriteLine("Admins:");
        Console.WriteLine("- Can change member status");
        Console.WriteLine("- Clear pending fines before allowing new borrowing");
        Console.WriteLine("- Delete members only when there are no active borrowings or unpaid fines");
        Console.WriteLine("- Use reports to track overdue books and payment history");
        PrintDivider();
    }

    static void ShowRoleGuide(UserRole role, MembershipType? membershipType = null)
    {
        if (role == UserRole.Admin)
        {
            // Admins need the operational rules, not the member plan details.
            PrintSystemMessage("Admin quick guide:");
            Console.WriteLine("- Manage members, books, borrowings, fines, and reports.");
            Console.WriteLine("- Borrowing is blocked for inactive/deactivated members.");
            Console.WriteLine("- Review overdue and pending fine reports before taking action.");
            return;
        }

        PrintSystemMessage("Member quick guide:");
        if (membershipType.HasValue)
        {
            // Membership tier controls borrow limit and loan period.
            Console.WriteLine($"- Your plan: {membershipType.Value}.");
            Console.WriteLine($"- Borrow limit: {GetBorrowLimit(membershipType.Value)} books.");
            Console.WriteLine($"- Borrow duration: {GetBorrowDuration(membershipType.Value)} days.");
        }
        Console.WriteLine("- Return books before the due date to avoid fines.");
        Console.WriteLine("- Pay only finalized fines after overdue books are returned.");
        Console.WriteLine("- If unpaid fines exceed ₹500, borrowing will be blocked until dues are cleared.");
    }

    static void ShowMembershipPlans()
    {
        PrintSystemMessage("Membership limits and borrow duration:");
        // Keep these values aligned with the rules enforced in the service layer.
        Console.WriteLine("- Basic: 2 books, 7 days");
        Console.WriteLine("- Student: 3 books, 10 days");
        Console.WriteLine("- Premium: 5 books, 15 days");
        Console.WriteLine("- Overdue fine: ₹10 per day");
        Console.WriteLine("- Borrowing is blocked when unpaid fines exceed ₹500");
        PrintDivider();
    }

    static T? SelectFromList<T>(string prompt, List<T> items, Func<T, string> displaySelector) where T : class
    {
        if (items == null || items.Count == 0)
        {
            PrintError("No items available to select.");
            return null;
        }

        while (true)
        {
            // Numbered selection keeps user input simple and avoids typing IDs manually.
            Console.WriteLine($"\n--- Selection List: {prompt} ---");
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {displaySelector(items[i])}");
            }
            Console.WriteLine($"{items.Count + 1}. [Cancel / Go Back]");

            Console.Write("\nEnter number: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice >= 1 && choice <= items.Count)
                    return items[choice - 1];
                if (choice == items.Count + 1)
                {
                    // Returning null here means the user explicitly cancelled.
                    PrintSystemMessage($"{prompt} selection cancelled.");
                    return null;
                }
            }
            PrintError("Invalid selection. Please enter a valid number from the list.");
        }
    }

    static int GetBorrowLimit(MembershipType type)
    {
        // Borrow limit depends on the membership tier.
        return type switch
        {
            MembershipType.Basic => 2,
            MembershipType.Student => 3,
            MembershipType.Premium => 5,
            _ => 0
        };
    }

    static int GetBorrowDuration(MembershipType type)
    {
        // Different membership tiers get different loan periods.
        return type switch
        {
            MembershipType.Basic => 7,
            MembershipType.Student => 10,
            MembershipType.Premium => 15,
            _ => 0
        };
    }

    static async Task<Member?> SelectMember(IMemberService memberService)
    {
        PrintSystemMessage("Fetching member list...");
        var members = await memberService.GetAllMembers();
        return SelectFromList("Members", members, m => $"{m.MemberName} | {m.Email} | {m.MembershipType}");
    }

    static async Task<BookCopy?> SelectAvailableCopy(IBookService bookService)
    {
        PrintSystemMessage("Searching for available books...");
        var availableCopies = await bookService.GetAvailableBooks();
        if (!availableCopies.Any())
        {
            PrintError("No books are currently available for borrowing.");
            return null;
        }

        // Group copies so the user picks a title first, then we select a copy.
        var distinctBooks = availableCopies
            .Select(c => c.Book)
            .Where(b => b != null)
            .GroupBy(b => b!.BookId)
            .Select(g => g.First())
            .ToList();

        var selectedBook = SelectFromList("Available Books", distinctBooks!, b => $"{b.Title} by {b.Author} ({b.Category?.CategoryName})");
        if (selectedBook == null) return null;

        return availableCopies.First(c => c.BookId == selectedBook.BookId);
    }

    static async Task<BookCategory?> SelectCategory(IBookService bookService)
    {
        var categories = await bookService.GetCategories();
        if (!categories.Any())
        {
            PrintError("No categories are available.");
            return null;
        }
        return SelectFromList("Categories", categories, c => c.CategoryName);
    }

    static async Task<Borrowing?> SelectActiveBorrowing(IBorrowingService borrowingService, int memberId)
    {
        var history = await borrowingService.GetMemberBorrowingHistory(memberId);
        // Only active borrowings can be returned.
        var active = history.Where(b => b.BorrowingStatus == BorrowingStatus.Active).ToList();
        if (!active.Any())
        {
            PrintError("This member has no active borrowings.");
            return null;
        }
        return SelectFromList("Select Book to Return", active, b => $"{b.Book?.Title} (Borrowed: {b.BorrowedDate:d})");
    }

    static async Task<FinePayment?> SelectPendingFine(IFineService fineService, int memberId)
    {
        var fines = await fineService.GetPendingFines(memberId);
        if (!fines.Any())
        {
            PrintError("No pending fines were found.");
            return null;
        }
        return SelectFromList("Pending Fines", fines, f => $"Amount: ₹{f.Amount} (Borrow ID: {f.BorrowId})");
    }

    static async Task<Book?> SelectBook(IBookService bookService)
    {
        var books = await bookService.SearchBooks(null, null, null);
        if (!books.Any())
        {
            PrintError("No books are available to select.");
            return null;
        }
        return SelectFromList("Books", books, b => $"{b.Title} by {b.Author}");
    }

    static async Task<BookCopy?> SelectCopyFromBook(IBookService bookService)
    {
        var book = await SelectBook(bookService);
        if (book == null)
        {
            PrintSystemMessage("Copy selection cancelled because no book was selected.");
            return null;
        }

        var copies = await bookService.GetCopiesByBookId(book.BookId);
        if (!copies.Any())
        {
            PrintError($"No copies are available for '{book.Title}'.");
            return null;
        }
        return SelectFromList($"Copies of {book.Title}", copies, c => $"Copy ID: {c.CopyId} | Status: {c.CopyStatus}");
    }
}

using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using Models.Entities;
using Models.Enums;

internal static partial class LibraryApp
{
    static async Task RunAdminMenu(
        IAuthService authService,
        IMemberService memberService,
        IBookService bookService,
        IBorrowingService borrowingService,
        IFineService fineService,
        IReportService reportService)
    {
        // Admin menu for the system.
        PrintHeader("Admin Guidance");
        ShowRoleGuide(UserRole.Admin);
        Pause();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Admin Menu =====");
            Console.WriteLine("1. Member Management");
            Console.WriteLine("2. Book Management");
            Console.WriteLine("3. Borrow Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Fine Management");
            Console.WriteLine("6. Reports");
            Console.WriteLine("7. Logout");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await HandleMemberMenu(memberService, authService);
                        break;
                    case "2":
                        await HandleBookMenu(bookService);
                        break;
                    case "3":
                        await HandleBorrowBook(memberService, bookService, borrowingService);
                        break;
                    case "4":
                        await HandleReturnBook(memberService, borrowingService);
                        break;
                    case "5":
                        await HandleFineMenu(memberService, fineService);
                        break;
                    case "6":
                        await HandleReportMenu(memberService, bookService, reportService);
                        break;
                    case "7":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task RunMemberMenu(
        Account account,
        IMemberService memberService,
        IBookService bookService,
        IBorrowingService borrowingService,
        IFineService fineService,
        IReportService reportService)
    {
        if (account.Member is null)
        {
            Console.WriteLine("No member profile linked to this account.");
            return;
        }

        var memberId = account.Member.MemberId;
        // Show borrowing rules before the member starts using the menus.
        PrintHeader("Member Guidance");
        ShowRoleGuide(UserRole.Member, account.Member.MembershipType);
        Pause();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Member Menu =====");
            Console.WriteLine("1. View My Profile");
            Console.WriteLine("2. View Available Books");
            Console.WriteLine("3. Search Books");
            Console.WriteLine("4. Borrow Book");
            Console.WriteLine("5. Return Book");
            Console.WriteLine("6. View My Borrowing History");
            Console.WriteLine("7. View My Pending Fines");
            Console.WriteLine("8. Pay My Fine");
            Console.WriteLine("9. View My Borrowing Summary");
            Console.WriteLine("10. Close My Account");
            Console.WriteLine("11. Logout");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        // Profile view also shows current borrowing and due status.
                        PrintHeader("My Profile");
                        Console.WriteLine($"Member Name: {account.Member.MemberName}");
                        Console.WriteLine($"Email:       {account.Member.Email}");
                        Console.WriteLine($"Phone:       {account.Member.PhoneNumber}");
                        Console.WriteLine($"Status:      {account.Member.MembershipStatus}");
                        Console.WriteLine($"Joined:      {account.Member.DateCreated:d}");
                        PrintDivider();

                        // borrowing history to derive active borrowings.
                        var activeB = await borrowingService.GetMemberBorrowingHistory(memberId);
                        var currentlyActive = activeB.Where(b => b.BorrowingStatus == BorrowingStatus.Active).ToList();

                        // These values come from the membership rules.
                        int limit = GetBorrowLimit(account.Member.MembershipType);
                        int duration = GetBorrowDuration(account.Member.MembershipType);

                        Console.WriteLine($"Membership:   {account.Member.MembershipType}");
                        Console.WriteLine($"Borrow Limit: {currentlyActive.Count} / {limit} books currently borrowed");
                        Console.WriteLine($"Policy:       Books allowed for {duration} days");
                        PrintDivider();

                        if (currentlyActive.Any())
                        {
                            Console.WriteLine("Current Borrowings:");
                            foreach (var b in currentlyActive)
                            {
                                var overdueDays = (DateTime.UtcNow.Date - b.DueDate.Date).Days;
                                string status;
                                if (overdueDays > 0)
                                {
                                    var accruedFine = overdueDays * 10;
                                    status = $"OVERDUE by {overdueDays} days (Accrued Fine: ₹{accruedFine})";
                                }
                                else
                                {
                                    status = $"{Math.Abs((b.DueDate.Date - DateTime.UtcNow.Date).Days)} days left";
                                }
                                Console.WriteLine($"- {b.Book?.Title} (Due: {b.DueDate:d}) -> {status}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("You have no active borrowings.");
                        }
                        Pause();
                        break;

                    case "2":
                        var available = await bookService.GetAvailableBooks();
                        if (!available.Any())
                        {
                            Console.WriteLine("No books are currently available.");
                        }
                        else
                        {
                            foreach (var b in available)
                            {
                                Console.WriteLine($"{b.CopyId} | {b.Book?.Title} | {b.Book?.Author} | {b.Book?.Category?.CategoryName}");
                            }
                        }
                        Pause();
                        break;

                    case "3":
                        PrintHeader("Search Books");
                        Console.Write("Title (optional): ");
                        var sTitle = Console.ReadLine();
                        Console.Write("Author (optional): ");
                        var sAuthor = Console.ReadLine();

                        Console.WriteLine("Filter by Category?");
                        var sCat = await SelectCategory(bookService);
                        int? sCatId = sCat?.CategoryId;

                        PrintSystemMessage("Searching...");
                        var sBooks = await bookService.SearchBooks(sTitle, sAuthor, sCatId);
                        PrintDivider();
                        if (!sBooks.Any())
                        {
                            Console.WriteLine("No books found matching your criteria.");
                        }
                        else
                        {
                            foreach (var b in sBooks)
                                Console.WriteLine($"- {b.Title} | {b.Author} | {b.Category?.CategoryName}");
                        }
                        Pause();
                        break;

                    case "4":
                        PrintHeader("Borrow a Book");
                        var copyToBorrow = await SelectAvailableCopy(bookService);
                        if (copyToBorrow == null)
                        {
                            PrintSystemMessage("Borrowing cancelled. No book copy was selected.");
                            Pause();
                            break;
                        }

                        try
                        {
                            PrintSystemMessage($"System: Processing borrowing for '{account.Member.MemberName}'...");
                            var b = await borrowingService.BorrowBook(memberId, copyToBorrow.CopyId);
                            PrintSuccess($"Successfully borrowed '{copyToBorrow.Book?.Title}'!");
                            Console.WriteLine($"Due Date: {b.DueDate:D}");
                        }
                        catch (DuplicateBorrowingException ex)
                        {
                            PrintError($"[DUPLICATE BORROW BLOCKED] {ex.Message}");
                        }
                        catch (FineLimitException ex)
                        {
                            PrintError($"[FINE RESTRICTION] {ex.Message}");
                            Console.WriteLine("Action Required: Please navigate to Fine Management to settle unpaid dues.");
                        }
                        catch (BorrowingException ex)
                        {
                            PrintError($"[LIMIT EXCEEDED] {ex.Message}");
                        }
                        catch (BookNotFoundException ex)
                        {
                            PrintError($"[BOOK UNAVAILABLE] {ex.Message}");
                        }
                        catch (InvalidMemberException ex)
                        {
                            PrintError($"[INVALID MEMBER PROFILE] {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            PrintFriendlyException(ex);
                        }
                        Pause();
                        break;

                    case "5":
                        PrintHeader("Return a Book");
                        var borrowingToReturn = await SelectActiveBorrowing(borrowingService, memberId);
                        if (borrowingToReturn == null)
                        {
                            PrintSystemMessage("Return cancelled. No active borrowing was selected.");
                            Pause();
                            break;
                        }

                        try
                        {
                            PrintSystemMessage($"System: Processing return for '{borrowingToReturn.Book?.Title}'...");
                            var result = await borrowingService.ReturnBook(borrowingToReturn.BorrowId, DateTime.UtcNow);
                            PrintSuccess("Book returned successfully!");
                            if (result.FinePayment != null)
                            {
                                PrintError($"A fine of ₹{result.FinePayment.Amount} has been generated due to late return.");
                            }
                        }
                        catch (Exception ex)
                        {
                            PrintFriendlyException(ex);
                        }
                        Pause();
                        break;

                    case "6":
                        PrintHeader("My Borrowing History");
                        var history = await borrowingService.GetMemberBorrowingHistory(memberId);
                        if (!history.Any())
                        {
                            Console.WriteLine("No history found.");
                        }
                        else
                        {
                            foreach (var item in history)
                            {
                                Console.WriteLine($"- {item.Book?.Title} | {item.BorrowingStatus} | Borrowed: {item.BorrowedDate:d}");
                            }
                        }
                        Pause();
                        break;

                    case "7":
                        PrintHeader("My Pending Fines");
                        // Pending fines are final; overdue active books are only accrued for now.
                        var pendingFines = await fineService.GetPendingFines(memberId);

                        var memberHistory = await borrowingService.GetMemberBorrowingHistory(memberId);
                        var overdueActive = memberHistory
                            .Where(b => b.BorrowingStatus == BorrowingStatus.Active && b.DueDate.Date < DateTime.UtcNow.Date)
                            .ToList();

                        if (!pendingFines.Any() && !overdueActive.Any())
                        {
                            PrintSuccess("You have no pending or accrued fines!");
                        }
                        else
                        {
                            if (pendingFines.Any())
                            {
                                Console.WriteLine("Finalized Fines (From Returned Books):");
                                foreach (var fine in pendingFines)
                                {
                                    Console.WriteLine($"- Borrow ID {fine.BorrowId} | Amount: ₹{fine.Amount}");
                                }
                            }

                            if (overdueActive.Any())
                            {
                                if (pendingFines.Any()) Console.WriteLine();
                                Console.WriteLine("Accrued Fines (From Overdue Books - Not Yet Returned):");
                                foreach (var b in overdueActive)
                                {
                                    var days = (DateTime.UtcNow.Date - b.DueDate.Date).Days;
                                    Console.WriteLine($"- {b.Book?.Title} | Due: {b.DueDate:d} | Overdue: {days} days | Accrued: ₹{days * 10}");
                                }
                                Console.WriteLine("[Note: Accrued fines are finalized once the book is returned.]");
                            }
                        }
                        Pause();
                        break;

                    case "8":
                        PrintHeader("Pay Fine");
                        var finesList = await fineService.GetPendingFines(memberId);
                        if (!finesList.Any())
                        {
                            PrintSystemMessage("You have no finalized fines to pay.");
                            Console.WriteLine("If you have overdue books (check your Profile), you must RETURN them first");
                            Console.WriteLine("to finalize the fine amount before it can be paid.");
                            Pause();
                            break;
                        }

                        var fineToPay = await SelectPendingFine(fineService, memberId);
                        if (fineToPay == null)
                        {
                            PrintSystemMessage("Fine payment cancelled. No fine was selected.");
                            Pause();
                            break;
                        }

                        try
                        {
                            PrintSystemMessage($"System: Processing payment of ₹{fineToPay.Amount}...");
                            await fineService.PayFine(fineToPay.FineId);
                            PrintSuccess("Fine paid successfully!");
                        }
                        catch (Exception ex)
                        {
                            PrintFriendlyException(ex);
                        }
                        Pause();
                        break;

                    case "9":
                        PrintHeader("Borrowing Summary");
                        var summary = await reportService.GetMemberBorrowingSummaryAsync(memberId);
                        if (summary is null)
                        {
                            Console.WriteLine("No summary found.");
                        }
                        else
                        {
                            Console.WriteLine($"- Active Borrowings:  {summary.ActiveBorrowings}");
                            Console.WriteLine($"- Returned Books:     {summary.ReturnedBorrowings}");
                            Console.WriteLine($"- Total Fines Paid:   ₹{summary.TotalFine}");
                        }
                        Pause();
                        break;

                    case "10":
                        // Account deletion is intentionally guarded because it is irreversible.
                        Console.WriteLine("WARNING: This will permanently delete your account and profile.");
                        Console.Write("Are you sure you want to proceed? (yes/no): ");
                        if (Console.ReadLine()?.ToLower() == "yes")
                        {
                            await memberService.DeleteMember(memberId);
                            Console.WriteLine("Your account has been closed. Goodbye!");
                            Pause();
                            return;
                        }
                        PrintSystemMessage("Account closure cancelled.");
                        Pause();
                        break;

                    case "11":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task HandleMemberMenu(IMemberService memberService, IAuthService authService)
    {
        while (true)
        {
            // Admins manage members.
            PrintHeader("Member Management");
            Console.WriteLine("1. Add Member");
            Console.WriteLine("2. View All Members");
            Console.WriteLine("3. Search Member by Email");
            Console.WriteLine("4. Search Member by Phone");
            Console.WriteLine("5. Update Membership Status");
            Console.WriteLine("6. Deactivate Member");
            Console.WriteLine("7. Delete Member");
            Console.WriteLine("8. Create Account for Member");
            Console.WriteLine("9. Back");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        // Basic validation keeps bad member data out of the database.
                        var name = ReadName("Member Name: ");
                        var email = ReadEmail("Email: ");
                        var phone = ReadPhone("Phone Number: ");
                        Console.Write("Membership Type (0=Basic, 1=Student, 2=Premium): ");
                        if (!Enum.TryParse<MembershipType>(Console.ReadLine(), out var membershipType))
                        {
                            Console.WriteLine("Invalid membership type.");
                            Pause();
                            break;
                        }
                        var member = await memberService.AddMember(name, email, phone, membershipType);
                        Console.WriteLine($"Member added. ID: {member.MemberId}");
                        Pause();
                        break;

                    case "2":
                        var members = await memberService.GetAllMembers();
                        foreach (var m in members)
                            Console.WriteLine($"{m.MemberId} | {m.MemberName} | {m.Email} | {m.PhoneNumber} | {m.MembershipType} | {m.MembershipStatus}");
                        Pause();
                        break;

                    case "3":
                        Console.Write("Email: ");
                        PrintMember(await memberService.SearchMemberByEmail(Console.ReadLine() ?? ""));
                        Pause();
                        break;

                    case "4":
                        Console.Write("Phone: ");
                        PrintMember(await memberService.SearchMemberByPhone(Console.ReadLine() ?? ""));
                        Pause();
                        break;

                    case "5":
                        // Status updates should only happen after selecting a real member.
                        var mUpdate = await SelectMember(memberService);
                        if (mUpdate == null)
                        {
                            PrintSystemMessage("No member was selected for status update.");
                            Pause();
                            break;
                        }

                        Console.Write("New Status (0=Active, 1=Inactive, 2=Deactivated): ");
                        if (!Enum.TryParse<MembershipStatus>(Console.ReadLine(), out var status))
                        {
                            PrintError("Invalid status.");
                            Pause();
                            break;
                        }
                        await memberService.UpdateMembershipStatus(mUpdate.MemberId, status);
                        PrintSuccess("Membership status updated.");
                        Pause();
                        break;

                    case "6":
                        var mDeactivate = await SelectMember(memberService);
                        if (mDeactivate == null)
                        {
                            PrintSystemMessage("No member was selected for deactivation.");
                            Pause();
                            break;
                        }

                        await memberService.DeactivateMember(mDeactivate.MemberId);
                        PrintSuccess("Member deactivated.");
                        Pause();
                        break;

                    case "7":
                        // Deletion is a separate action because it can remove linked data.
                        var mDelete = await SelectMember(memberService);
                        if (mDelete == null)
                        {
                            PrintSystemMessage("No member was selected for deletion.");
                            Pause();
                            break;
                        }

                        PrintError("DANGER: This will permanently delete the member and their account.");
                        Console.Write("Are you sure? (yes/no): ");
                        if (Console.ReadLine()?.ToLower() == "yes")
                        {
                            await memberService.DeleteMember(mDelete.MemberId);
                            PrintSuccess("Member deleted successfully.");
                        }
                        else
                        {
                            PrintSystemMessage("Member deletion cancelled.");
                        }
                        Pause();
                        break;

                    case "8":
                        var mAccount = await SelectMember(memberService);
                        if (mAccount == null)
                        {
                            PrintSystemMessage("No member was selected for account creation.");
                            Pause();
                            break;
                        }

                        var accUsername = ReadRequiredString("New Username: ");
                        var accPassword = ReadRequiredString("New Password: ");
                        await authService.Register(accUsername, accPassword, UserRole.Member, mAccount.MemberId);
                        PrintSuccess($"Account for '{mAccount.MemberName}' created successfully.");
                        Pause();
                        break;

                    case "9":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task HandleBookMenu(IBookService bookService)
    {
        while (true)
        {
            PrintHeader("Book Management");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Add Book Copy");
            Console.WriteLine("3. View Available Books");
            Console.WriteLine("4. Search Book");
            Console.WriteLine("5. Mark Copy as Damaged / Unavailable");
            Console.WriteLine("6. Back");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        // A category must be selected before the book can be created.
                        var selectedCat = await SelectCategory(bookService);
                        if (selectedCat == null)
                        {
                            PrintSystemMessage("Book creation cancelled. No category was selected.");
                            Pause();
                            break;
                        }

                        var title = ReadRequiredString("Title: ");
                        var author = ReadRequiredString("Author: ");
                        Console.Write("Description (optional): ");
                        var description = Console.ReadLine();

                        PrintSystemMessage("System: Saving book information...");
                        var book = await bookService.AddBook(selectedCat.CategoryId, title, author, description);
                        PrintSuccess($"Book '{book.Title}' added successfully.");
                        Pause();
                        break;

                    case "2":
                        // Copies are separate from titles so inventory stays accurate.
                        var bookToCopy = await SelectBook(bookService);
                        if (bookToCopy == null)
                        {
                            PrintSystemMessage("Book copy creation cancelled. No book was selected.");
                            Pause();
                            break;
                        }

                        PrintSystemMessage($"System: Creating new copy for '{bookToCopy.Title}'...");
                        var copy = await bookService.AddBookCopy(bookToCopy.BookId);
                        PrintSuccess($"Book copy created successfully. Copy ID: {copy.CopyId}");
                        Pause();
                        break;

                    case "3":
                        var available = await bookService.GetAvailableBooks();
                        foreach (var b in available)
                            Console.WriteLine($"{b.CopyId} | {b.Book?.Title} | {b.Book?.Author} | {b.Book?.Category?.CategoryName} | {b.CopyStatus}");
                        Pause();
                        break;

                    case "4":
                        PrintHeader("Search Books");
                        Console.Write("Title (optional): ");
                        var aTitle = Console.ReadLine();
                        Console.Write("Author (optional): ");
                        var aAuthor = Console.ReadLine();

                        Console.WriteLine("Filter by Category?");
                        var aCat = await SelectCategory(bookService);
                        int? aCatId = aCat?.CategoryId;

                        PrintSystemMessage("Searching...");
                        var aBooks = await bookService.SearchBooks(aTitle, aAuthor, aCatId);
                        PrintDivider();
                        if (!aBooks.Any())
                        {
                            Console.WriteLine("No books found matching your criteria.");
                        }
                        else
                        {
                            foreach (var b in aBooks)
                                Console.WriteLine($"- {b.Title} | {b.Author} | {b.Category?.CategoryName}");
                        }
                        Pause();
                        break;

                    case "5":
                        // Damaged/unavailable copies should not be borrowable.
                        var selectedCopy = await SelectCopyFromBook(bookService);
                        if (selectedCopy == null)
                        {
                            PrintSystemMessage("Copy status update cancelled. No copy was selected.");
                            Pause();
                            break;
                        }

                        Console.Write("New Status (0=Available, 1=Borrowed, 2=Damaged, 3=Unavailable): ");
                        if (!Enum.TryParse<CopyStatus>(Console.ReadLine(), out var copyStatus))
                        {
                            PrintError("Invalid status.");
                            Pause();
                            break;
                        }

                        PrintSystemMessage($"System: Updating status for Copy ID {selectedCopy.CopyId}...");
                        await bookService.MarkCopyStatus(selectedCopy.CopyId, copyStatus);
                        PrintSuccess("Copy status updated successfully.");
                        Pause();
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task HandleBorrowBook(IMemberService memberService, IBookService bookService, IBorrowingService borrowingService)
    {
        // Damaged copies: hidden from borrowing because they are not Available
        PrintHeader("Borrow a Book");

        var selectedMember = await SelectMember(memberService);
        if (selectedMember == null)
        {
            PrintSystemMessage("Borrowing cancelled. No member was selected.");
            Pause();
            return;
        }

        var selectedCopy = await SelectAvailableCopy(bookService);
        if (selectedCopy == null)
        {
            PrintSystemMessage("Borrowing cancelled. No book copy was selected.");
            Pause();
            return;
        }

        try
        {
            // BorrowingService enforces business rules and uses a transaction.
            PrintSystemMessage($"System: Processing borrowing for '{selectedMember.MemberName}'...");
            var borrowing = await borrowingService.BorrowBook(selectedMember.MemberId, selectedCopy.CopyId);
            PrintSuccess($"Successfully borrowed '{selectedCopy.Book?.Title}'!");
            Console.WriteLine($"Due Date: {borrowing.DueDate:D}");
        }
        catch (DuplicateBorrowingException ex)
        {
            PrintError($"[DUPLICATE BORROW BLOCKED] {ex.Message}");
        }
        catch (FineLimitException ex)
        {
            PrintError($"[FINE RESTRICTION] {ex.Message}");
            Console.WriteLine("Action Required: Direct member to Fine Management to settle unpaid dues.");
        }
        catch (BorrowingException ex)
        {
            PrintError($"[LIMIT EXCEEDED] {ex.Message}");
        }
        catch (BookNotFoundException ex)
        {
            PrintError($"[BOOK UNAVAILABLE] {ex.Message}");
        }
        catch (InvalidMemberException ex)
        {
            PrintError($"[INVALID MEMBER PROFILE] {ex.Message}");
        }
        catch (Exception ex)
        {
            PrintError($"[SYSTEM ERROR] {ex.Message}");
        }
        Pause();
    }

    static async Task HandleReturnBook(IMemberService memberService, IBorrowingService borrowingService)
    {
        PrintHeader("Return a Book");

        var member = await SelectMember(memberService);
        if (member == null)
        {
            PrintSystemMessage("Return cancelled. No member was selected.");
            Pause();
            return;
        }

        var borrowing = await SelectActiveBorrowing(borrowingService, member.MemberId);
        if (borrowing == null)
        {
            PrintSystemMessage("Return cancelled. No active borrowing was selected.");
            Pause();
            return;
        }

        try
        {
            // Returning late can create a fine record automatically.
            PrintSystemMessage($"System: Processing return for '{borrowing.Book?.Title}'...");
            var result = await borrowingService.ReturnBook(borrowing.BorrowId, DateTime.UtcNow);
            PrintSuccess("Book returned successfully!");
            if (result.FinePayment != null)
            {
                PrintError($"A fine of ₹{result.FinePayment.Amount} has been generated due to late return.");
            }
        }
        catch (Exception ex)
        {
            PrintFriendlyException(ex);
        }
        Pause();
    }

    static async Task HandleFineMenu(IMemberService memberService, IFineService fineService)
    {
        while (true)
        {
            // Fine management.
            PrintHeader("Fine Management");
            Console.WriteLine("1. View Pending Fines");
            Console.WriteLine("2. Pay Fine");
            Console.WriteLine("3. View Fine History");
            Console.WriteLine("4. Back");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        // Show unpaid fines only.
                        var member = await SelectMember(memberService);
                        if (member == null)
                        {
                            PrintSystemMessage("No member was selected.");
                            Pause();
                            break;
                        }

                        var pendingFines = await fineService.GetPendingFines(member.MemberId);
                        PrintDivider();
                        Console.WriteLine($"Pending Fines for {member.MemberName}:");
                        if (!pendingFines.Any())
                        {
                            Console.WriteLine("No pending fines found for this member.");
                        }
                        else
                        {
                            foreach (var fine in pendingFines)
                                Console.WriteLine($"ID: {fine.FineId} | Borrow ID: {fine.BorrowId} | Amount: ₹{fine.Amount}");
                        }
                        Pause();
                        break;

                    case "2":
                        // Payment only works for finalized unpaid fine records.
                        var fMember = await SelectMember(memberService);
                        if (fMember == null)
                        {
                            PrintSystemMessage("No member was selected.");
                            Pause();
                            break;
                        }

                        var fToPay = await SelectPendingFine(fineService, fMember.MemberId);
                        if (fToPay == null)
                        {
                            PrintSystemMessage("Fine payment cancelled. No fine was selected.");
                            Pause();
                            break;
                        }

                        PrintSystemMessage($"System: Processing payment of ₹{fToPay.Amount} for {fMember.MemberName}...");
                        await fineService.PayFine(fToPay.FineId);
                        PrintSuccess("Fine paid successfully.");
                        Pause();
                        break;

                    case "3":
                        // Full history is useful for support and auditing.
                        var historyMember = await SelectMember(memberService);
                        if (historyMember == null)
                        {
                            PrintSystemMessage("No member was selected.");
                            Pause();
                            break;
                        }

                        var history = await fineService.GetFineHistory(historyMember.MemberId);
                        PrintDivider();
                        Console.WriteLine($"Fine History for {historyMember.MemberName}:");
                        if (!history.Any())
                        {
                            Console.WriteLine("No fine history found for this member.");
                        }
                        else
                        {
                            foreach (var fine in history)
                                Console.WriteLine($"ID: {fine.FineId} | Amount: ₹{fine.Amount} | Status: {fine.PaidStatus} | Date: {fine.DatePaid}");
                        }
                        Pause();
                        break;

                    case "4":
                        return;

                    default:
                        PrintError("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task HandleReportMenu(IMemberService memberService, IBookService bookService, IReportService reportService)
    {
        while (true)
        {
            // Reports are readonly summaries for admin oversight.
            Console.Clear();
            Console.WriteLine("===== Reports =====");
            Console.WriteLine("1. Currently Borrowed Books");
            Console.WriteLine("2. Overdue Books");
            Console.WriteLine("3. Members with Pending Fines");
            Console.WriteLine("4. Most Borrowed Books");
            Console.WriteLine("5. Available Books by Category");
            Console.WriteLine("6. Member Borrowing History");
            Console.WriteLine("7. Member Borrowing Summary");
            Console.WriteLine("8. Back");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        var current = await reportService.GetCurrentlyBorrowedBooksAsync();
                        if (!current.Any())
                        {
                            Console.WriteLine("No books are currently borrowed.");
                        }
                        else
                        {
                            foreach (var b in current)
                                Console.WriteLine($"{b.BorrowId} | {b.Member?.MemberName} | {b.Book?.Title} | Due: {b.DueDate:d}");
                        }
                        Pause();
                        break;

                    case "2":
                        var overdue = await reportService.GetOverdueBooksAsync();
                        if (!overdue.Any())
                        {
                            Console.WriteLine("No overdue books found.");
                        }
                        else
                        {
                            foreach (var b in overdue)
                                Console.WriteLine($"{b.BorrowId} | {b.Member?.MemberName} | {b.Book?.Title} | Due: {b.DueDate:d}");
                        }
                        Pause();
                        break;

                    case "3":
                        var members = await reportService.GetMembersWithPendingFinesAsync();
                        if (!members.Any())
                        {
                            Console.WriteLine("No members currently have pending fines.");
                        }
                        else
                        {
                            foreach (var m in members)
                                Console.WriteLine($"{m.MemberId} | {m.MemberName} | {m.Email}");
                        }
                        Pause();
                        break;

                    case "4":
                        var popular = await reportService.GetMostBorrowedBooksAsync();
                        if (!popular.Any())
                        {
                            Console.WriteLine("No borrowing data is available yet.");
                        }
                        else
                        {
                            foreach (var item in popular)
                                Console.WriteLine($"{item.BookTitle} | Count: {item.BorrowCount}");
                        }
                        Pause();
                        break;

                    case "5":
                        // Availability by category is a separate report path.
                        var category = await SelectCategory(bookService);
                        if (category == null)
                        {
                            PrintSystemMessage("Report cancelled. No category was selected.");
                            Pause();
                            break;
                        }

                        var byCategory = await reportService.GetAvailableBooksByCategoryAsync(category.CategoryId);
                        PrintDivider();
                        Console.WriteLine($"Available Books in {category.CategoryName}:");
                        if (!byCategory.Any())
                        {
                            Console.WriteLine("No available books found for this category.");
                        }
                        else
                        {
                            foreach (var item in byCategory)
                                Console.WriteLine($"{item.Title} by {item.Author}");
                        }
                        Pause();
                        break;

                    case "6":
                        // Borrowing history is memberspecific, so select the member first.
                        var histMember = await SelectMember(memberService);
                        if (histMember == null)
                        {
                            PrintSystemMessage("Report cancelled. No member was selected.");
                            Pause();
                            break;
                        }

                        var history = await reportService.GetMemberBorrowingHistoryAsync(histMember.MemberId);
                        PrintDivider();
                        Console.WriteLine($"Borrowing History for {histMember.MemberName}:");
                        if (!history.Any())
                        {
                            Console.WriteLine("No borrowing history found for this member.");
                        }
                        else
                        {
                            foreach (var b in history)
                                Console.WriteLine($"{b.Book?.Title} | Status: {b.BorrowingStatus} | Borrowed: {b.BorrowedDate:d} | Due: {b.DueDate:d} | Returned: {(b.ReturnDate.HasValue ? b.ReturnDate.Value.ToShortDateString() : "Pending")}");
                        }
                        Pause();
                        break;

                    case "7":
                        // Summary gives a quick roll-up of activity and payments.
                        var summMember = await SelectMember(memberService);
                        if (summMember == null)
                        {
                            PrintSystemMessage("Report cancelled. No member was selected.");
                            Pause();
                            break;
                        }

                        var summary = await reportService.GetMemberBorrowingSummaryAsync(summMember.MemberId);
                        PrintDivider();
                        if (summary is null)
                        {
                            Console.WriteLine("No summary data available for this member.");
                        }
                        else
                        {
                            Console.WriteLine($"Borrowing Summary for {summMember.MemberName}:");
                            Console.WriteLine($"- Active Borrowings:   {summary.ActiveBorrowings}");
                            Console.WriteLine($"- Returned Books:      {summary.ReturnedBorrowings}");
                            Console.WriteLine($"- Total Fines Paid:    ₹{summary.TotalFine}");
                        }
                        Pause();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintFriendlyException(ex);
                Pause();
            }
        }
    }

    static async Task HandleRegister(IAuthService authService)
    {
        PrintHeader("Member Registration");
        ShowMembershipPlans();
        try
        {
            var name = ReadName("Full Name: ");
            var email = ReadEmail("Email: ");
            var phone = ReadPhone("Phone Number: ");

            Console.WriteLine("\nMembership Types:");
            Console.WriteLine("0. Basic (2 Books, 7 Days)");
            Console.WriteLine("1. Student (3 Books, 10 Days)");
            Console.WriteLine("2. Premium (5 Books, 15 Days)");
            Console.Write("Select Membership Type: ");
            if (!Enum.TryParse<MembershipType>(Console.ReadLine(), out var membershipType))
            {
                membershipType = MembershipType.Basic;
            }

            Console.WriteLine("\n--- Account Details ---");
            var username = ReadRequiredString("Desired Username: ");
            var password = ReadRequiredString("Desired Password: ");

            PrintSystemMessage("System: Creating your profile and account...");
            await authService.RegisterFullMember(username, password, name, email, phone, membershipType);

            PrintSuccess("Registration successful! You can now login with your username and password.");
        }
        catch (Exception ex)
        {
            PrintFriendlyException(ex);
        }
        Pause();
    }
}

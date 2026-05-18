using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class BorrowingService : IBorrowingService
{
    private readonly LibraryDbContext _context;
    private readonly IMemberService _memberService;
    private readonly IBookService _bookService;

    // fine settings
    private const decimal FineLimit = 500m;
    private const decimal FinePerDay = 10m;

    public BorrowingService(LibraryDbContext context, IMemberService memberService, IBookService bookService)
    {
        _context = context;
        _memberService = memberService;
        _bookService = bookService;
    }

    public async Task<Borrowing> BorrowBook(int memberId, int copyId)
    {
        // transaction used to keep borrowing process safe
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var member = await _memberService.GetMemberById(memberId);

            if (member is null)
                throw new InvalidMemberException("Member not found.");

            // only active members can borrow books
            if (member.MembershipStatus != MembershipStatus.Active)
                throw new InvalidMemberException($"Membership is {member.MembershipStatus.ToString().ToLower()}. Borrowing is not allowed.");

            var unpaidFine = await _context.MemberFineAmountResults
                .FromSqlRaw("SELECT calculate_member_fine({0}) AS total_unpaid_fine", memberId) //function call
                .AsNoTracking()
                .SingleAsync();

            // blocking borrowing if fine exceeds limit
            if (unpaidFine.TotalUnpaidFine > FineLimit)
                throw new FineLimitException("Unpaid fine exceeds ₹500. Please clear dues first.");

            var activeBorrowCount = await _context.Borrowings
                .CountAsync(x => x.MemberId == memberId && x.BorrowingStatus == BorrowingStatus.Active);

            if (activeBorrowCount >= GetBorrowLimit(member.MembershipType))
                throw new BorrowingException("Borrowing limit exceeded.");

            var copy = await _bookService.GetCopyById(copyId);

            if (copy is null)
                throw new BookNotFoundException("Book copy not found.");

            if (copy.CopyStatus != CopyStatus.Available)
                throw new BookNotFoundException("No available copies for this book.");

            // prevents borrowing same book again before return
            var duplicateActiveBorrow = await _context.Borrowings.AnyAsync(x =>
                x.MemberId == memberId &&
                x.BookId == copy.BookId &&
                x.BorrowingStatus == BorrowingStatus.Active);

            if (duplicateActiveBorrow)
                throw new DuplicateBorrowingException("Member has already borrowed this book and not returned it.");

            var borrowedDate = DateTime.UtcNow;

            var borrowing = new Borrowing
            {
                MemberId = memberId,
                BookId = copy.BookId,
                CopyId = copyId,
                BorrowedDate = borrowedDate,
                DueDate = borrowedDate.AddDays(GetBorrowDuration(member.MembershipType)),
                BorrowingStatus = BorrowingStatus.Active
            };

            copy.CopyStatus = CopyStatus.Borrowed;

            _context.Borrowings.Add(borrowing);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return borrowing;
        }
        catch
        {
            // rollback everything if any error happens
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Borrowing> ReturnBook(int borrowId, DateTime returnDate)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var borrowing = await _context.Borrowings
                .Include(x => x.BookCopy)
                .FirstOrDefaultAsync(x => x.BorrowId == borrowId);

            if (borrowing is null)
                throw new BorrowingException("Borrowing record not found.");

            if (borrowing.BorrowingStatus == BorrowingStatus.Returned)
                throw new BorrowingException("Book is already returned.");

            borrowing.ReturnDate = returnDate;
            borrowing.BorrowingStatus = BorrowingStatus.Returned;

            // making the copy available again
            borrowing.BookCopy.CopyStatus = CopyStatus.Available;

            // calculating overdue fine
            var overdueDays = Math.Max(0, (returnDate.Date - borrowing.DueDate.Date).Days); // 0 to handle negative days - returned before due

            if (overdueDays > 0)
            {
                _context.FinePayments.Add(new FinePayment
                {
                    BorrowId = borrowing.BorrowId,
                    MemberId = borrowing.MemberId,
                    Amount = overdueDays * FinePerDay, // fine per day
                    PaidStatus = PaymentStatus.Unpaid,
                    DateCreated = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return borrowing;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Borrowing>> GetCurrentBorrowings()
    {
        try{
            return await _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.Book)
                .Include(b => b.BookCopy)
                .Where(b => b.BorrowingStatus == BorrowingStatus.Active)
                .OrderByDescending(b => b.BorrowedDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
                throw new BorrowingException("Failed to retrieve current borrowings.", ex);       
        }
    }

    public async Task<List<Borrowing>> GetOverdueBorrowings()
    {
        try
        {
            return await _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.Book)
                .Include(b => b.BookCopy)
                .Where(b => b.BorrowingStatus == BorrowingStatus.Active && b.DueDate < DateTime.UtcNow)
                .OrderBy(b => b.DueDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new BorrowingException("Failed to retrieve overdue borrowings.", ex);
        }
    }

    public async Task<List<Borrowing>> GetMemberBorrowingHistory(int memberId)
    {
        try{
            return await _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.BookCopy)
                .Where(b => b.MemberId == memberId)
                .OrderByDescending(b => b.BorrowedDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new BorrowingException("Failed to retrieve member borrowing history.", ex);
        }
    }

    // returns max books allowed based on membership type
    private static int GetBorrowLimit(MembershipType membershipType)
    {
        return membershipType switch
        {
            MembershipType.Basic => 2,
            MembershipType.Student => 3,
            MembershipType.Premium => 5,
            _ => 0
        };
    }

    // returns borrowing days based on membership type
    private static int GetBorrowDuration(MembershipType membershipType)
    {
        return membershipType switch
        {
            MembershipType.Basic => 7,
            MembershipType.Student => 10,
            MembershipType.Premium => 15,
            _ => 0
        };
    }
}

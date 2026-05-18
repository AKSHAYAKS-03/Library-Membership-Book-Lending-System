using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class ReportService : IReportService
{
    private readonly LibraryDbContext _context;

    public ReportService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Borrowing>> GetCurrentlyBorrowedBooksAsync()
    {
        try{
            return await _context.Borrowings
            .Include(x => x.Member)
            .Include(x => x.Book)
                .ThenInclude(x => x.Category)
            .Include(x => x.BookCopy)
            .Where(x => x.BorrowingStatus == BorrowingStatus.Active)
            .OrderByDescending(x => x.BorrowedDate)
            .ToListAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve currently borrowed books.", ex);
        }
    }

    public async Task<List<Borrowing>> GetOverdueBooksAsync()
    {
        try{
        return await _context.Borrowings
            .Include(x => x.Member)
            .Include(x => x.Book)
                .ThenInclude(x => x.Category)
            .Include(x => x.BookCopy)
            .Where(x => x.BorrowingStatus == BorrowingStatus.Active && x.DueDate.Date < DateTime.UtcNow.Date)
            .OrderBy(x => x.DueDate)
            .ToListAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve overdue books.", ex);
        }
    }

    public async Task<List<Member>> GetMembersWithPendingFinesAsync()
    {
        try{
        return await _context.Members
            .Where(m => _context.FinePayments.Any(fp =>
                fp.MemberId == m.MemberId &&
                fp.PaidStatus == PaymentStatus.Unpaid))
            .OrderBy(x => x.MemberName)
            .ToListAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve members with pending fines.", ex);
        }
    }

    public async Task<List<(string BookTitle, int BorrowCount)>> GetMostBorrowedBooksAsync()
    {
        try{
        var data = await _context.Borrowings
            .GroupBy(x => x.Book.Title)
            .Select(g => new
            {
                BookTitle = g.Key,
                BorrowCount = g.Count()
            })
            .OrderByDescending(x => x.BorrowCount)
            .ThenBy(x => x.BookTitle)
            .ToListAsync();

        return data
            .Select(x => (x.BookTitle, x.BorrowCount))
            .ToList();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve most borrowed books.", ex);
        }
    }

    public async Task<List<AvailableBookCopyResult>> GetAvailableBooksByCategoryAsync(int categoryId)
    {
        try{
        return await _context.AvailableBookCopyResults
            .FromSqlRaw("SELECT * FROM get_available_books_by_category({0})", categoryId)
            .AsNoTracking()
            .ToListAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve available books by category.", ex);
        }
    }

    public async Task<List<Borrowing>> GetMemberBorrowingHistoryAsync(int memberId)
    {
        try{
        return await _context.Borrowings
            .Include(x => x.Member)
            .Include(x => x.Book)
                .ThenInclude(x => x.Category)
            .Include(x => x.BookCopy)
            .Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.BorrowedDate)
            .ToListAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve member borrowing history.", ex);
        }
    }

    public async Task<MemberBorrowingSummary?> GetMemberBorrowingSummaryAsync(int memberId)
    {
        try{
        return await _context.MemberBorrowingSummaries
            .FromSqlRaw("SELECT * FROM get_member_borrowing_summary({0})", memberId)
            .AsNoTracking()
            .SingleOrDefaultAsync();
        }
        catch(Exception ex){
            throw new BorrowingException("Failed to retrieve member borrowing summary.", ex);
        }
    }
}

using DataAccessLayer;
using Models.Entities;

namespace BusinessLayer.Interfaces;

public interface IReportService
{
    Task<List<Borrowing>> GetCurrentlyBorrowedBooksAsync();
    Task<List<Borrowing>> GetOverdueBooksAsync();
    Task<List<Member>> GetMembersWithPendingFinesAsync();
    Task<List<(string BookTitle, int BorrowCount)>> GetMostBorrowedBooksAsync();
    Task<List<AvailableBookCopyResult>> GetAvailableBooksByCategoryAsync(int categoryId);
    Task<List<Borrowing>> GetMemberBorrowingHistoryAsync(int memberId);
    Task<MemberBorrowingSummary?> GetMemberBorrowingSummaryAsync(int memberId);
}

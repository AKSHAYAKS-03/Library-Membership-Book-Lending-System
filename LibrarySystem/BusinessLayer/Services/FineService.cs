using BusinessLayer.Exceptions;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Enums;

namespace BusinessLayer.Services;

public class FineService : IFineService
{
    private readonly LibraryDbContext _context;

    public FineService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> GetMemberPendingFine(int memberId)
    {
        try
        {
            var result = await _context.MemberFineAmountResults
                .FromSqlRaw("SELECT calculate_member_fine({0}) AS total_unpaid_fine", memberId)
                .AsNoTracking()
                .SingleAsync();

            return result.TotalUnpaidFine;
        }
        catch (Exception ex)
        {
            throw new FineLimitException("Failed to retrieve member pending fine.", ex);
        }
    }

    public async Task<List<FinePayment>> GetPendingFines(int memberId)
    {
        try{
            return await _context.FinePayments
                .Include(x => x.Borrowing)
                    .ThenInclude(x => x.Book)
                .Include(x => x.Member)
                .Where(x => x.MemberId == memberId && x.PaidStatus == PaymentStatus.Unpaid)
                .OrderByDescending(x => x.DateCreated)
                .ToListAsync();
        }
        catch(Exception ex){
            throw new FineLimitException("Failed to retrieve pending fines.", ex);
        }
    }

    public async Task<List<FinePayment>> GetFineHistory(int memberId)
    {
        try{
            return await _context.FinePayments
                        .Include(x => x.Borrowing)
                            .ThenInclude(x => x.Book)
                        .Include(x => x.Member)
                        .Where(x => x.MemberId == memberId)
                        .OrderByDescending(x => x.DateCreated)
                        .ToListAsync();
        }
        catch(Exception ex){
            throw new FineLimitException("Failed to retrieve fine history.", ex);
        }
        
    }

    public async Task PayFine(int fineId)
    {
        
        var fine = await _context.FinePayments.FirstOrDefaultAsync(x => x.FineId == fineId);

        if (fine is null)
            throw new FineLimitException("Fine record not found.");

        if (fine.PaidStatus == PaymentStatus.Paid)
            throw new FineLimitException("Fine already paid.");

        fine.PaidStatus = PaymentStatus.Paid;
        fine.DatePaid = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}

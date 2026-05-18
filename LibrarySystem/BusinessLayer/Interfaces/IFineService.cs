using Models.Entities;

namespace BusinessLayer.Interfaces
{
        
    public interface IFineService
    {
        Task<decimal> GetMemberPendingFine(int memberId);
        Task<List<FinePayment>> GetPendingFines(int memberId);
        Task<List<FinePayment>> GetFineHistory(int memberId);
        Task PayFine(int fineId);
    }
}


using Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interfaces
{
    public interface IBorrowingService
    {
        Task<Borrowing> BorrowBook(int memberId, int copyId);
        Task<Borrowing> ReturnBook(int borrowId, DateTime returnDate);
        Task<List<Borrowing>> GetCurrentBorrowings();
        Task<List<Borrowing>> GetOverdueBorrowings();
        Task<List<Borrowing>> GetMemberBorrowingHistory(int memberId);
    }

}
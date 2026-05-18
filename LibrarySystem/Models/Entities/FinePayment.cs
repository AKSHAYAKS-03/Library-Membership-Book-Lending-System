using Models.Enums;

namespace Models.Entities
{
    public class FinePayment
    {
        public int FineId { get; set; }

        public int BorrowId { get; set; }

        public int MemberId { get; set; }

        public decimal Amount { get; set; }

        public PaymentStatus PaidStatus { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DatePaid { get; set; }

        public Borrowing Borrowing { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}

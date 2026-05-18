using Models.Enums;

namespace Models.Entities
{
    public class Borrowing
    {
        public int BorrowId { get; set; }

        public int MemberId { get; set; }

        public int BookId { get; set; }

        public int CopyId { get; set; }

        public DateTime BorrowedDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public BorrowingStatus BorrowingStatus { get; set; }

        public Member Member { get; set; } = null!;

        public Book Book { get; set; } = null!;

        public BookCopy BookCopy { get; set; } = null!;

        public FinePayment? FinePayment { get; set; }
    }
}

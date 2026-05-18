namespace DataAccessLayer;
// Mapped to represent the output of the stored function
public class MemberBorrowingSummary
{
    public int MemberId { get; set; }

    public int ActiveBorrowings { get; set; }

    public int ReturnedBorrowings { get; set; }

    public decimal TotalFine { get; set; }
}

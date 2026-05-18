namespace DataAccessLayer;

public class MemberFineSummary
{
    public int MemberId { get; set; }

    public decimal TotalUnpaidFine { get; set; }
}

//  Used to structure the complex pending fines list for reporting.
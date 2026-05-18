namespace DataAccessLayer;

// Mapped to represent the output of the stored function
public class AvailableBookCopyResult
{
    public int CopyId { get; set; }

    public int BookId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;


    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string CopyStatus { get; set; } = string.Empty;

    public DateTime DateAdded { get; set; }
}



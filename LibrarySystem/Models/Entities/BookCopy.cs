using Models.Enums;

namespace Models.Entities
{
    public class BookCopy
    {
        public int CopyId { get; set; }

        public int BookId { get; set; }

        public CopyStatus CopyStatus { get; set; }

        public DateTime DateAdded { get; set; }

        public Book Book { get; set; } = null!;

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}

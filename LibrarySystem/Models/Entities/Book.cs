using System.ComponentModel.DataAnnotations;

namespace Models.Entities
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime DateCreated { get; set; }

        public BookCategory Category { get; set; } = null!;

        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}

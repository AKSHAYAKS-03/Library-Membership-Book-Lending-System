using System.ComponentModel.DataAnnotations;

namespace Models.Entities
{
    public class BookCategory
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

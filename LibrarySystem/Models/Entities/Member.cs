using System.ComponentModel.DataAnnotations;
using Models.Enums;

namespace Models.Entities
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        [StringLength(150)]
        public string MemberName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid Indian mobile number. Must be 10 digits starting with 6-9.")] //regrex 
        [StringLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public MembershipType MembershipType { get; set; }

        [Required]
        public MembershipStatus MembershipStatus { get; set; }

        public DateTime DateCreated { get; set; }

        public Account? Account { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

        public ICollection<FinePayment> FinePayments { get; set; } = new List<FinePayment>();
    }
}

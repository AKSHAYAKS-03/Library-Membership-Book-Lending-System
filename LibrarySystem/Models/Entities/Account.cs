using System.ComponentModel.DataAnnotations;
using Models.Enums;

namespace Models.Entities
{
    public class Account
    {
        public int AccountId { get; set; }

        public int? MemberId { get; set; }

        [Required] //annotations
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        public Member? Member { get; set; }
    }
}

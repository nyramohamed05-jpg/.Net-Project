using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [StringLength(15, ErrorMessage = "FirstName Between 3 and 15", MinimumLength = 3)]
        [MaxLength(15)]
        public string FirstName { get; set; }

        [StringLength(15, ErrorMessage = "LastName Between 3 and 15", MinimumLength = 3)]
        [MaxLength(15)]
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; } = "Email@example.com";

        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        [MinLength(6,ErrorMessage ="Password must have at least 6 lettters")]
        public string password { get; set; }

    }
}

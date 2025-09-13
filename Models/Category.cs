using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [StringLength(50, ErrorMessage = "Name Between 10 and 50", MinimumLength = 10)]
        [MaxLength(50)]
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}

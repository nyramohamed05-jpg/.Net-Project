using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [StringLength(25, ErrorMessage = "Titel Between 3 and 25", MinimumLength = 3)]
        [MaxLength(25)]
        public string Titel { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public string ImagePath { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
    }
}

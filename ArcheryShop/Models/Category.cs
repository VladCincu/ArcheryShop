using System.ComponentModel.DataAnnotations;

namespace ArcheryShop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele categoriei este obligatoriu.")]
        [StringLength(100)]
        [Display(Name = "Nume categorie")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Descriere")]
        public string? Description { get; set; }

        [Required]
        [StringLength(120)]
        public string Slug { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArcheryShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele produsului este obligatoriu.")]
        [StringLength(150)]
        [Display(Name = "Nume produs")]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Descriere")]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000, ErrorMessage = "Pretul trebuie sa fie pozitiv.")]
        [Display(Name = "Pret (RON)")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stocul nu poate fi negativ.")]
        [Display(Name = "Stoc")]
        public int Stock { get; set; }

        [StringLength(50)]
        [Display(Name = "Producator")]
        public string? Brand { get; set; }

        [StringLength(50)]
        [Display(Name = "Cod produs (SKU)")]
        public string? Sku { get; set; }

        [StringLength(500)]
        [Display(Name = "URL imagine")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Produs recomandat")]
        public bool IsFeatured { get; set; }

        [Required]
        [Display(Name = "Categorie")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [NotMapped]
        public string ImageUrlOrPlaceholder => string.IsNullOrWhiteSpace(ImageUrl)
            ? "/images/no-image.svg"
            : ImageUrl!;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArcheryShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Display(Name = "Data comenzii")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Status")]
        public OrderStatus Status { get; set; } = OrderStatus.Noua;

        [Required(ErrorMessage = "Numele complet este obligatoriu.")]
        [StringLength(150)]
        [Display(Name = "Nume complet")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresa este obligatorie.")]
        [StringLength(300)]
        [Display(Name = "Adresa de livrare")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Orasul este obligatoriu.")]
        [StringLength(100)]
        [Display(Name = "Oras")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu.")]
        [Phone(ErrorMessage = "Numar de telefon invalid.")]
        [Display(Name = "Telefon")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Emailul este obligatoriu.")]
        [EmailAddress(ErrorMessage = "Adresa de email invalida.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Observatii")]
        public string? Notes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

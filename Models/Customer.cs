using System.ComponentModel.DataAnnotations;

namespace InvoicePanel.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage="Customer name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship: ek customer ki multiple invoices ho skti hain(laravel hasMany)
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    }
    
}
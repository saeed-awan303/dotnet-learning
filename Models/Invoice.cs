using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InvoicePanel.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public int CustomerId { get; set; }

        // Navigation propert (laravel belongsTO)
        public Customer? Customer { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

        [Column(TypeName="decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName="decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName="decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName="decimal(18,2)")]
        public decimal GrandTotal { get; set; } 

        [StringLength(20)]
        public string Status { get; set; } = "unpaid";

        public string? Notes { get; set; }

        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();


    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicePanel.Models
{
    public class InvoiceItem{

        public int Id { get; set; }

        [Required]
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName="decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName="decimal(18,2)")]
        public decimal Total { get; set;}
    }
    
}
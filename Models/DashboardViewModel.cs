namespace InvoicePanel.Models
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; }      // Paid Invoices ka total
        public decimal PendingAmount { get; set; }     // Unpaid/Overdue ka total
        public int OverdueCount { get; set; }

        public List<Invoice> RecentInvoices { get; set; } = new List<Invoice>();
    }
}

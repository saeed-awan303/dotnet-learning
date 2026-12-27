using InvoicePanel.Data;
using InvoicePanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InvoicePanel.Services;

namespace InvoicePanel.Controllers
{
    [Authorize]
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. List: Get /Invoices

        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoice
                            .Include(i => i.Customer) // in laravel : with('customer)
                            .OrderByDescending(i =>i.Id)
                            .ToListAsync();
            return View(invoices);
        }

        // 2. Create (Form): Get /Invoices/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = new SelectList(await _context.Customer.ToListAsync(),"Id","Name");

            // Auto-generate Invoice number (e.g., INV-2026-0001)
            var lastInvoice = await _context.Invoice.OrderByDescending(i => i.Id).FirstOrDefaultAsync();
            int nextNumber = (lastInvoice?.Id ?? 0 ) +1;

            var model = new Invoice
            {
                InvoiceNumber= $"INV-{DateTime.Now.Year}-{nextNumber:D4}",
                InvoiceDate = DateTime.Today,
                DueDate= DateTime.Today.AddDays(7),
                Items = new List<InvoiceItem> { new InvoiceItem { Quantity =1}}
            };
            return View(model);
        }

        //3. CREATE (Save) : POST /Invoices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Invoice invoice)
        {
            // filter empty items
            invoice.Items = invoice.Items
                            .Where(i => !string.IsNullOrWhiteSpace(i.Description) && i.Quantity > 0)
                            .ToList();

            if(!invoice.Items.Any())
            {
                ModelState.AddModelError("","Please add at least one valid iine item.");
            }

            if(ModelState.IsValid)
            {
                // server side calculation for securiy purpose
                decimal subTotal = 0;
                foreach (var item in invoice.Items)
                {
                    item.Total = item.Quantity * item.UnitPrice;
                    subTotal += item.Total;
                }

                invoice.SubTotal = subTotal;
                invoice.GrandTotal = (subTotal + invoice.TaxAmount) - invoice.Discount;
                _context.Invoice.Add(invoice);
                await _context.SaveChangesAsync();

                TempData["Success"]=$"Invoice { invoice.InvoiceNumber} created successfully!";
                return RedirectToAction(nameof(Details), new { id=invoice.Id});

            }
            ViewBag.Customers = new SelectList(await _context.Customer.ToListAsync(), "Id","Name",invoice.CustomerId);
            return View(invoice);
        }

        // 4. DETAILS / PREVIEW: GET  /Invoices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var invoice = await _context.Invoice
                .Include(i => i.Customer)
                .Include(i => i.Items)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null) return NotFound();

            return View(invoice);
        }

        //5. Update status: POST /Invoices/MarkAsPaid/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var invoice = await _context.Invoice.FindAsync(id);
            if( invoice != null)
            {
                invoice.Status = "paid";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Invoice marked as Paid!";
            }

            return RedirectToAction(nameof(Details), new {id});
        }

        //6 . delete: post /Invoices/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoice.FindAsync(id);
            if(invoice != null)
            {
                _context.Invoice.Remove(invoice);
                await _context.SaveChangesAsync();
                TempData["Success"]="Invoice deleted!";
            }
            return RedirectToAction(nameof(Index));
        }

        // 7. DOWNLOAD PDF: GET /Invoices/DownloadPdf/5
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var invoice = await _context.Invoice
                            .Include(i => i.Customer)
                            .Include(i =>i.Items)
                            .FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null) return NotFound();
            var pdfService = new InvoicePdfService();
            byte[] pdfBytes = pdfService.GenerateInvoicePdf(invoice);

            return File(pdfBytes, "applicaiton/pdf",$"{invoice.InvoiceNumber}.pdf");

        }

    }
}
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InvoicePanel.Models;
using Microsoft.AspNetCore.Authorization;
using InvoicePanel.Data;
using Microsoft.EntityFrameworkCore;
namespace InvoicePanel.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    public HomeController( ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var  today = DateTime.Today;
        var viewModel = new DashboardViewModel
        {
            TotalCustomers = await _context.Customer.CountAsync(),
            TotalInvoices = await _context.Invoice.CountAsync(),
            TotalRevenue = await _context.Invoice
                            .Where(i=> i.Status=="paid")
                            .SumAsync(i=>(decimal?)i.GrandTotal) ?? 0,
            PendingAmount = await _context.Invoice
                            .Where(i=>i.Status=="paid")
                            .SumAsync(i=>(decimal?)i.GrandTotal) ?? 0,
            OverdueCount = await _context.Invoice
                            .CountAsync(i=>i.Status != "paid" && i.DueDate < today),
            RecentInvoices = await _context.Invoice
                            .Include(i=>i.Customer)
                            .OrderByDescending(i=>i.Id)
                            .Take(5)
                            .ToListAsync()
        };
        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

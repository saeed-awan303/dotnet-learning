using InvoicePanel.Data;
using InvoicePanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoicePanel.Controllers;

[Authorize]
public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;

    //Dependency Injection (DbContext)
    public CustomersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. List: GET /Customers
    public async Task<IActionResult> Index() 
    {
        var customers = await _context.Customer
                        .OrderByDescending(c => c.CreatedAt )
                        .ToListAsync();
        return View(customers);
    }

    // 2. Create (Form): GET /Customers/Create
    public IActionResult Create()
    {
        return View();
    }

    // 3. Create (Save): POST /Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if(ModelState.IsValid)
        {
            customer.CreatedAt = DateTime.Now;
            _context.Add(customer);
            await _context.SaveChangesAsync();
            TempData["Success"]="Customer Addes Successfully";
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    // 4. EDIT (Form): GET /Customers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if( id== null) return NotFound();
        var customer = await _context.Customer.FindAsync(id);
        if (customer == null) return NotFound();

        return View(customer);
    }

    //5. EDIT (Update): POST /Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Customer customer)
    {
        if( id != customer.Id) return NotFound();
        if(ModelState.IsValid)
        {
            _context.Update(customer);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Customer updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }
    // 6. DELETE: POST /Customers/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _context.Customer.FindAsync(id);
        if( customer != null)
        {
            _context.Customer.Remove(customer);
            await _context.SaveChangesAsync();
            TempData["Success"]="Customer deleted successfully.";
        }
        return RedirectToAction(nameof(Index));
    }

}
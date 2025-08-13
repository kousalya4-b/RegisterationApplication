using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegisterationApplication.Data;
using RegisterationApplication.Models;

public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomersController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

    public async Task<IActionResult> Index()
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Account");

        var customers = await _context.Customers
            .Where(c => c.UserId == CurrentUserId)
            .ToListAsync();

        return View(customers);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Account");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        ModelState.Clear();
        if (!ModelState.IsValid) return View(customer);
        customer.UserId = CurrentUserId!.Value;
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null || customer.UserId != CurrentUserId) return NotFound();

        return View(customer);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Customer customer)
    {
        ModelState.Clear();

        if (!ModelState.IsValid) return View(customer);

        var existing = await _context.Customers.FindAsync(customer.Id);
        if (existing == null || existing.UserId != CurrentUserId) return NotFound();

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.Phone = customer.Phone;
        existing.City = customer.City;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null || customer.UserId != CurrentUserId) return NotFound();

        return View(customer);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer != null && customer.UserId == CurrentUserId)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

using EcommerceWeb.Data;
using EcommerceWeb.Filters;
using EcommerceWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWeb.Areas.Admin.Controllers;

[Area("Admin")]
[AdminSessionAuthorize]
public class CustomersController : Controller
{
    private readonly AppDbContext _context;

    public CustomersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Customers
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => u.FullName.Contains(search) 
                                  || u.Email.Contains(search) 
                                  || (u.Phone != null && u.Phone.Contains(search))
                                  || (u.City != null && u.City.Contains(search)));
            ViewData["Search"] = search;
        }

        var customers = await query.OrderByDescending(u => u.CreatedDate).ToListAsync();
        return View(customers);
    }

    // GET: /Admin/Customers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // GET: /Admin/Customers/Create
    public IActionResult Create()
    {
        return View(new User { CreatedDate = DateTime.UtcNow });
    }

    // POST: /Admin/Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Gender,BirthDate,Phone,Email,Address,City")] User user)
    {
        // Check for duplicate email
        if (await _context.Users.AnyAsync(u => u.Email == user.Email))
        {
            ModelState.AddModelError("Email", "A user with this email address already exists.");
        }

        if (ModelState.IsValid)
        {
            user.CreatedDate = DateTime.UtcNow;
            _context.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Customer '{user.FullName}' registered successfully.";
            return RedirectToAction(nameof(Index));
        }

        return View(user);
    }

    // GET: /Admin/Customers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Users.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: /Admin/Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Gender,BirthDate,Phone,Email,Address,City,CreatedDate")] User user)
    {
        if (id != user.Id)
        {
            return NotFound();
        }

        // Check for duplicate email (excluding self)
        if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.Id != user.Id))
        {
            ModelState.AddModelError("Email", "Another user already uses this email address.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Customer '{user.FullName}' was updated.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await UserExists(user.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        return View(user);
    }

    // GET: /Admin/Customers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: /Admin/Customers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await _context.Users.FindAsync(id);
        if (customer != null)
        {
            _context.Users.Remove(customer);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Customer '{customer.FullName}' was deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> UserExists(int id)
    {
        return await _context.Users.AnyAsync(e => e.Id == id);
    }
}

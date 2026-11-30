using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcommerceWeb.Data;
using EcommerceWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWeb.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // GET: / or /Home/Index
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Products.AsNoTracking().Where(p => p.Status);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search) || (p.Unit != null && p.Unit.Contains(search)));
            ViewData["Search"] = search;
        }

        var products = await query.OrderByDescending(p => p.CreatedDate).ToListAsync();
        return View(products);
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

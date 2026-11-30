using EcommerceWeb.Data;
using EcommerceWeb.Filters;
using EcommerceWeb.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWeb.Areas.Admin.Controllers;

[Area("Admin")]
[Route("Admin/[controller]/[action]")]
public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Auth/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // If already logged in, redirect to Products index
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString(AdminSessionAuthorizeAttribute.SessionKey)))
        {
            return RedirectToAction("Index", "Products", new { area = "Admin" });
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Admin/Auth/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Query database for admin credentials
        var admin = await _context.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Username == model.Username && a.Password == model.Password);

        if (admin == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        // Save admin details in HttpContext.Session
        HttpContext.Session.SetString(AdminSessionAuthorizeAttribute.SessionKey, admin.Username);
        HttpContext.Session.SetInt32("AdminId", admin.Id);

        TempData["SuccessMessage"] = $"Welcome back, {admin.Username}!";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Products", new { area = "Admin" });
    }

    // POST: /Admin/Auth/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // Clear all session values
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login), "Auth", new { area = "Admin" });
    }
}

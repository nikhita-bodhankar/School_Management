using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication16.Data;
using WebApplication16.Models;

public class AccountController : Controller
{
    private readonly SchoolDbContext _db;

    public AccountController(SchoolDbContext db)
    {
        _db = db;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, string returnUrl = null)
        {
        var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        if (user == null)
        {
            ViewBag.Error = "Invalid email or password";
            return View();
        }

        var claims = new List<Claim>
{
    // 🔑 REQUIRED for all dashboards
    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),

    new Claim(ClaimTypes.Name, user.FullName),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role),

    // Useful custom claim
    new Claim("ClassId", user.ClassId?.ToString() ?? "")
};


        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        //if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        //    return Redirect(returnUrl);

        if (user.Role == "Admin")
            return RedirectToAction("Dashboard", "Admin");

        if (user.Role == "Teacher")
            return RedirectToAction("Dashboard", "Teacher");

        return RedirectToAction("Index", "Calendar");


        //return RedirectToAction("Index", "Calendar");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}

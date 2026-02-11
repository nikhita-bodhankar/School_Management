using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication16.Data;
using WebApplication16.Models;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly SchoolDbContext db;

    public AdminController(SchoolDbContext db)
    {
        this.db = db;
    }

    public IActionResult Dashboard()
    {
        ViewBag.Classes = db.Classes.ToList();
        return View();
    }

    // Add Class
    [HttpPost]
    public IActionResult AddClass(string className)
    {
        db.Classes.Add(new Class { ClassName = className });
        db.SaveChanges();
        return RedirectToAction("Dashboard");
    }

    // Add Teacher / Student
    [HttpPost]
    public IActionResult AddUser(User model)
    {
        db.Users.Add(model);
        db.SaveChanges();
        return RedirectToAction("Dashboard");
    }
}

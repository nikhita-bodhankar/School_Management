using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication16.Data;
using WebApplication16.Models;

[Authorize(Roles = "Teacher")]
public class TeacherController : Controller
{
    private readonly SchoolDbContext db;

    public TeacherController(SchoolDbContext db)
    {
        this.db = db;
    }

    public IActionResult Dashboard()
    {
        int teacherId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var teacher = db.Users.First(x => x.UserId == teacherId);

        ViewBag.ClassId = teacher.ClassId;
        ViewBag.ClassName = db.Classes
            .Where(c => c.ClassId == teacher.ClassId)
            .Select(c => c.ClassName)
            .FirstOrDefault();

        return View();
    }

    [HttpPost]
    public IActionResult AddHomework(CalendarEvent model)
    {
        try
        {
            model.CreatedBy = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            model.EventType = "Homework";

            if (string.IsNullOrWhiteSpace(model.Description))
                return Json(new { success = false, message = "Description is required" });

            db.CalendarEvents.Add(model);
            db.SaveChanges();

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

}

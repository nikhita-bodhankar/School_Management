using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication16.Data;

namespace WebApplication16.Controllers
{
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class CalendarController : Controller
    {
        private readonly SchoolDbContext db;


        public CalendarController(SchoolDbContext db)
        {
            this.db = db;
        }


        public IActionResult Index()
        {
            return View();
        }


        public IActionResult GetStudentEvents(int classId, int studentId)
        {
            var data = db.CalendarEvents
            .Where(x => x.ClassId == classId)
            .Select(x => new
            {
                x.EventId,
                x.Title,
                x.EventDate,
                Submitted = db.HomeworkSubmissions
            .Any(s => s.EventId == x.EventId && s.StudentId == studentId)
            }).ToList();


            return Json(data);
        }
    }
}

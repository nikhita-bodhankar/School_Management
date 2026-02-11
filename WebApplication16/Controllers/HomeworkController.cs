using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using WebApplication16.Data;
using WebApplication16.Models;
using WebApplication16.ViewModels;

namespace WebApplication16.Controllers
{
    public class HomeworkController : Controller
    {
        private readonly SchoolDbContext db;
        private readonly IWebHostEnvironment _env;

        public HomeworkController(SchoolDbContext context, IWebHostEnvironment env)
        {
            db = context;
            _env = env;
        }


        [HttpPost]
        public async Task<IActionResult> Submit(HomeworkSubmitVM model)
        {
            try
            {
                var submission = new HomeworkSubmission
                {
                    EventId = model.EventId,
                    StudentId = model.StudentId,
                    TextAnswer = model.TextAnswer,
                    SubmittedOn = DateTime.Now,
                    IsOnTime = true
                };

                db.HomeworkSubmissions.Add(submission);
                await db.SaveChangesAsync();

                if (model.Images != null && model.Images.Count > 0)
                {
                    foreach (var img in model.Images)
                    {
                        var uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads");

                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await img.CopyToAsync(stream);
                        }

                        db.HomeworkImages.Add(new HomeworkImage
                        {
                            SubmissionId = submission.SubmissionId,
                            ImagePath = "/Uploads/" + fileName
                        });
                    }
                }

                await db.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public IActionResult Submit(int eventId)
        {
            ViewBag.EventId = eventId;
            return View();
        }


    }
}

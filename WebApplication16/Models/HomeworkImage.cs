using System.ComponentModel.DataAnnotations;

namespace WebApplication16.Models
{
    public class HomeworkImage
    {

        [Key] // 👈 PRIMARY KEY
        public int ImageId { get; set; }

        public int SubmissionId { get; set; }

        public string ImagePath { get; set; }

        public HomeworkSubmission Submission { get; set; }
    }
}

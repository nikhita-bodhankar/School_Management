using System.ComponentModel.DataAnnotations;

namespace WebApplication16.Models
{
    public class HomeworkSubmission
    {
        [Key] // 👈 PRIMARY KEY
        public int SubmissionId { get; set; }

        public int EventId { get; set; }
        public int StudentId { get; set; }

        public string TextAnswer { get; set; }
        public DateTime SubmittedOn { get; set; }

        public bool IsOnTime { get; set; }

        public ICollection<HomeworkImage> Images { get; set; }
    }
}

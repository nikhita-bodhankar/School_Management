namespace WebApplication16.Models
{
    using System.ComponentModel.DataAnnotations;

    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        // Make sure this property exists
        public string Password { get; set; }

        public string Role { get; set; } // Admin, Teacher, Student
        public int? ClassId { get; set; }
    }

}

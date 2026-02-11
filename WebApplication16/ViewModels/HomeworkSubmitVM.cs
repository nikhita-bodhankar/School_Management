namespace WebApplication16.ViewModels
{
    public class HomeworkSubmitVM
    {
        public int EventId { get; set; }
        public int StudentId { get; set; }
        public string TextAnswer { get; set; }
        public List<IFormFile> Images { get; set; }
    }
}

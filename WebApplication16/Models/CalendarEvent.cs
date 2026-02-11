using System.ComponentModel.DataAnnotations;

namespace WebApplication16.Models
{
    public class CalendarEvent
    {
        [Key] // 👈 PRIMARY KEY
        public int EventId { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime EventDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int ClassId { get; set; }
        public string EventType { get; set; }
        public int CreatedBy { get; set; } // TeacherId
    }
}

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication16.Models;

namespace WebApplication16.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
                
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<CalendarEvent> CalendarEvents { get; set; }
        public DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public DbSet<HomeworkImage> HomeworkImages { get; set; }

    }
}

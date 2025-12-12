using Microsoft.EntityFrameworkCore;
using Student.Models;

namespace Student.Data
{
    public class StudentContext : DbContext
    {
        public StudentContext(DbContextOptions<StudentContext> options)
            : base(options)
        {
        }

        public DbSet<Models.Student> Students { get; set; }
    }
}

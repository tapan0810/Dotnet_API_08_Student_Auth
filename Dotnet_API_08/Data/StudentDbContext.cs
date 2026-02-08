using Dotnet_API_08.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dotnet_API_08.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<User> Users => Set<User>();
    }
}

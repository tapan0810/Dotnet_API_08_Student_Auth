using Dotnet_API_08.Data;
using Dotnet_API_08.Dtos;
using Dotnet_API_08.Dtos.StudentDtos;
using Microsoft.EntityFrameworkCore;
using Dotnet_API_08.Entities;


namespace Dotnet_API_08.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _context;

        public StudentService(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentDto>> GetAll(int userId)
        {
            return await _context.Students.

                Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToListAsync();
        }

        public async Task<StudentDto?> Create(int userID,CreateStudentDto student)
        {
            if (student is null)
                return null;

            var stud = new Student
            {

                Name = student.Name,
                Email = student.Email,

            };

            _context.Students.Add(stud);
            await _context.SaveChangesAsync();

            return new StudentDto
            {
                Id = stud.Id,
                Name = stud.Name,
                Email = stud.Email,
             
            };
        }
    }
}

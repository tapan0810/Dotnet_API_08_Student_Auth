using Dotnet_API_08.Dtos;
using Dotnet_API_08.Dtos.StudentDtos;


namespace Dotnet_API_08.Services
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAll(int userId);
        Task<StudentDto?> Create(int userId,CreateStudentDto student);
    }
}

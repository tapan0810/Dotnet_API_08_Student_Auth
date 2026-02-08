namespace Dotnet_API_08.Dtos
{
    public class StudentDto
    {
        public record CreateStudentDto(string Name,string Email);
        public record UpdateStudent(string Name,string Email);
        public record StudentsDto(int Id,string Name,string Email);
    }
}

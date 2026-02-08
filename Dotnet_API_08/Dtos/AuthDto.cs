namespace Dotnet_API_08.Dtos
{
    public class AuthDto
    {
        public record RegisterDto(string UserName, string Password);
        public record LoginDto(string UserName , string Password);
        public record AuthResponseDto(string Toekn);
    }
}

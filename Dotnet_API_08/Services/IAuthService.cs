using static Dotnet_API_08.Dtos.AuthDto;

namespace Dotnet_API_08.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto register);
        Task<AuthResponseDto> Login(LoginDto login);
    }
}

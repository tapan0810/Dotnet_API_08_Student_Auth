using Dotnet_API_08.Data;
using Dotnet_API_08.Entities;
using Dotnet_API_08.Helpers;
using Microsoft.EntityFrameworkCore;
using static Dotnet_API_08.Dtos.AuthDto;

namespace Dotnet_API_08.Services
{
    public class AuthService : IAuthService
    {
        private readonly StudentDbContext _context;
        private readonly JwtTokenHelper _jwtHelper;

        public AuthService(StudentDbContext context, JwtTokenHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        // ---------------- REGISTER ----------------
        public async Task<AuthResponseDto> Register(RegisterDto register)
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .AnyAsync(u => u.UserName == register.UserName);

            if (existingUser)
                throw new Exception("User already exists");

            // Hash password using BCrypt
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(register.Password);

            var user = new User
            {
                UserName = register.UserName,
                HashPassword = hashedPassword
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate JWT token
            var token = _jwtHelper.GenerateToken(user.Id);

            return new AuthResponseDto(token);
        }

        // ---------------- LOGIN ----------------
        public async Task<AuthResponseDto> Login(LoginDto login)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == login.UserName);

            if (user is null)
                throw new UnauthorizedAccessException("Invalid Credentials");

            // Verify password using BCrypt
            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(login.Password, user.HashPassword);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid Credentials");

            // Generate JWT token
            var token = _jwtHelper.GenerateToken(user.Id);

            return new AuthResponseDto(token);
        }
    }
}

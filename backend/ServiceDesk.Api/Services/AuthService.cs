namespace ServiceDesk.Api.Services;

using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.DTOs.Users;
using ServiceDesk.Api.DTOs.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    private readonly IJwtService _jwtService;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(AppDbContext db, IJwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
    }


    public async Task<UserResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var emailExists = await _db.Users.AnyAsync(user => user.Email == dto.Email);

        if (emailExists == true)
        {
            return null;
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Role = UserRole.Employee,

        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new UserResponseDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = UserRole.Employee,

        };

    }


    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {

        var user = await _db.Users.FirstOrDefaultAsync(user => user.Email == dto.Email);

        if (user == null)
        {
            return null;
        }

        var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            User = new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            },
            Token = token,

        };

    }


}

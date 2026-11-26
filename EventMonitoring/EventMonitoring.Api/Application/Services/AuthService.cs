using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EventMonitoring.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly EventMonitoringDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        EventMonitoringDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var emailExists = await _context.Users
            .AnyAsync(user => user.Email == request.Email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Користувач із таким email вже існує."
            );
        }

        var user = new Domain.Entities.User
        {
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return GenerateToken(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(user => user.Email == request.Email);

        if (user is null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Невірний email або пароль."
            );
        }

        return GenerateToken(user);
    }

    private AuthResponse GenerateToken(Domain.Entities.User user)
    {
        var secretKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT key is not configured"
            );

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)
            ),
            SecurityAlgorithms.HmacSha256
        );

        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(_configuration["Jwt:ExpiresMinutes"] ?? "120")
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.Email,
            user.FullName,
            user.Role
        );
    }
}
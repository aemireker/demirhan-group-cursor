using DemirhanGroup.Core.DTOs.Auth;
using DemirhanGroup.Core.Helpers;
using DemirhanGroup.Data.Context;
using DemirhanGroup.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DemirhanGroup.Core.Services;

public class AuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto?> Login(LoginRequestDto request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);

        if (user == null)
            return null;

        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            return null;

        var token = JwtHelper.GenerateToken(
            user.Id,
            user.Email,
            user.Role.ToString(),
            _configuration["JwtSettings:Secret"]!,
            _configuration["JwtSettings:Issuer"]!,
            _configuration["JwtSettings:Audience"]!,
            int.Parse(_configuration["JwtSettings:ExpiryMinutes"]!)
        );

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            Token = token,
            IsApproved = user.IsApproved
        };
    }

    public async Task<AuthResponseDto?> Register(RegisterRequestDto request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (existingUser != null)
            return null;

        var user = new User
        {
            Email = request.Email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            CompanyName = request.CompanyName,
            TaxNumber = request.TaxNumber,
            Role = UserRole.Customer,
            IsApproved = false
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = JwtHelper.GenerateToken(
            user.Id,
            user.Email,
            user.Role.ToString(),
            _configuration["JwtSettings:Secret"]!,
            _configuration["JwtSettings:Issuer"]!,
            _configuration["JwtSettings:Audience"]!,
            int.Parse(_configuration["JwtSettings:ExpiryMinutes"]!)
        );

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            Token = token,
            IsApproved = user.IsApproved
        };
    }
}
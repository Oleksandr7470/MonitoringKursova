using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly EventMonitoringDbContext _context;

    public AdminController(EventMonitoringDbContext context)
    {
        _context = context;
    }

    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetUsers()
    {
        var users = await _context.Users
            .OrderBy(user => user.Id)
            .Select(user => new UserResponse(
                user.Id,
                user.Email,
                user.FullName,
                user.Role
            ))
            .ToListAsync();

        return Ok(users);
    }
}

public record UserResponse(
    int Id,
    string Email,
    string FullName,
    string Role
);
namespace EventMonitoring.Api.Application.DTOs;

public record RegisterRequest(
    string Email,
    string Password,
    string FullName,
    string Role = "Viewer"
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    string Role
);
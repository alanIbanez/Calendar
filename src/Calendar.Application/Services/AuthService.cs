using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Calendar.Domain.Services;
using Calendar.Domain.ValueObjects;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;

namespace Calendar.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRepository<Role> _roles;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IConfiguration _configuration;
    private readonly ITimeZoneService _timeZoneService;

    public AuthService(IUserRepository users, IRepository<Role> roles, IJwtTokenGenerator tokenGenerator, IConfiguration configuration, ITimeZoneService timeZoneService)
    {
        _users = users;
        _roles = roles;
        _tokenGenerator = tokenGenerator;
        _configuration = configuration;
        _timeZoneService = timeZoneService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var existingByUsername = await _users.GetByUsernameAsync(request.Username, ct);
        if (existingByUsername != null) throw new InvalidOperationException("Username already exists");
        var existingByEmail = await _users.GetByEmailAsync(request.Email, ct);
        if (existingByEmail != null) throw new InvalidOperationException("Email already exists");

        var role = (await _roles.ListAsync(r => r.Description == "User", ct)).FirstOrDefault();
        if (role == null)
        {
            role = await _roles.AddAsync(new Role { Description = "User" }, ct);
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            TimeZoneId = request.TimeZoneId,
            RoleId = role.Id,
        };
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        await _users.AddAsync(user, ct);

        await _timeZoneService.SetInitialTimeZoneAsync(user.Id, request.TimeZoneId, ct);

        var options = GetJwtOptions();
        var token = _tokenGenerator.GenerateToken(user, new[] { role.Description }, options);
        return new AuthResponse(token, DateTime.UtcNow.AddMinutes(options.ExpirationMinutes));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        User? user = await _users.GetByUsernameAsync(request.UsernameOrEmail, ct)
            ?? await _users.GetByEmailAsync(request.UsernameOrEmail, ct);
        if (user == null) throw new InvalidOperationException("Invalid credentials");

        var ok = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!ok) throw new InvalidOperationException("Invalid credentials");

        var roles = await _roles.ListAsync(r => r.Id == user.RoleId, ct);
        var options = GetJwtOptions();
        var token = _tokenGenerator.GenerateToken(user, roles.Select(r => r.Description), options);
        return new AuthResponse(token, DateTime.UtcNow.AddMinutes(options.ExpirationMinutes));
    }

    private JwtOptions GetJwtOptions()
    {
        var section = _configuration.GetSection("Jwt");
        return new JwtOptions
        {
            Issuer = section[nameof(JwtOptions.Issuer)] ?? string.Empty,
            Audience = section[nameof(JwtOptions.Audience)] ?? string.Empty,
            SecretKey = section[nameof(JwtOptions.SecretKey)] ?? string.Empty,
            ExpirationMinutes = int.TryParse(section[nameof(JwtOptions.ExpirationMinutes)], out var m) ? m : 60,
        };
    }
}
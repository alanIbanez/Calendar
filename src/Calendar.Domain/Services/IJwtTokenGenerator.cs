using Calendar.Domain.Entities;
using Calendar.Domain.ValueObjects;

namespace Calendar.Domain.Services;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IEnumerable<string> roles, JwtOptions options);
}
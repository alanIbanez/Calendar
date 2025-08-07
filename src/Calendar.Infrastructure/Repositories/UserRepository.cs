using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Calendar.Infrastructure.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(CalendarDbContext dbContext) : base(dbContext)
    {
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return DbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return DbContext.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }
}
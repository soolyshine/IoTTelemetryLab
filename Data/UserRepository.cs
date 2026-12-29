using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken ct = default) =>
        context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName, ct);

    public Task<bool> UserNameExistsAsync(string userName, CancellationToken ct = default) =>
        context.Users.AnyAsync(u => u.UserName == userName, ct);

    public async Task AddAsync(AppUser user, CancellationToken ct = default)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync(ct);
    }
}

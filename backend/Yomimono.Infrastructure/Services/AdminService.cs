using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Yomimono.Domain.Common;
using Yomimono.Domain.Entities;
using Yomimono.Infrastructure.Data;

namespace Yomimono.Infrastructure.Services;

/// <summary>
/// Mantém a conta admin (definida em Admin:Email) com a role Admin e dona dos livros sem dono,
/// que são os livros cadastrados antes de existir o conceito de dono.
/// </summary>
public class AdminService(
    UserManager<User> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    AppDbContext dbContext,
    IConfiguration configuration)
{
    private string? AdminEmail => configuration["Admin:Email"];

    public bool IsAdminEmail(string? email) =>
        !string.IsNullOrWhiteSpace(AdminEmail) && !string.IsNullOrWhiteSpace(email) &&
        string.Equals(email.Trim(), AdminEmail.Trim(), StringComparison.OrdinalIgnoreCase);

    /// <summary>Executado no startup: garante a role e promove o admin configurado, se já existir.</summary>
    public async Task ProvisionAsync(CancellationToken cancellationToken = default)
    {
        await EnsureRoleAsync();

        if (string.IsNullOrWhiteSpace(AdminEmail))
            return;

        var admin = await userManager.FindByEmailAsync(AdminEmail.Trim());
        if (admin is not null)
            await PromoteIfAdminAsync(admin, cancellationToken);
    }

    public async Task PromoteIfAdminAsync(User user, CancellationToken cancellationToken = default)
    {
        if (!IsAdminEmail(user.Email))
            return;

        await EnsureRoleAsync();
        if (!await userManager.IsInRoleAsync(user, Roles.Admin))
            await userManager.AddToRoleAsync(user, Roles.Admin);

        await dbContext.Books
            .IgnoreQueryFilters()
            .Where(b => b.UserId == null)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.UserId, user.Id), cancellationToken);
    }

    private async Task EnsureRoleAsync()
    {
        if (!await roleManager.RoleExistsAsync(Roles.Admin))
            await roleManager.CreateAsync(new IdentityRole<Guid>(Roles.Admin));
    }
}

using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.AspNetCore.Http;

namespace GCTL.Data.Persistence;

public sealed class ApplicationDbContextDesignTimeFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer((string?)null)
            .Options;

        return new ApplicationDbContext(
            options,
            new HttpCurrentActorAccessor(new HttpContextAccessor()),
            TimeProvider.System);
    }
}

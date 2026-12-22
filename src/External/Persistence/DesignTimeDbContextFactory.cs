using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Umbrella.Persistence;

/// <summary>Used only by the EF Core tools (dotnet ef) to create migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<UmbrellaDbContext>
{
    public UmbrellaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<UmbrellaDbContext>()
            .UseSqlite("Data Source=design-time.db3")
            .Options;

        return new UmbrellaDbContext(options);
    }
}

using Microsoft.EntityFrameworkCore;
using LinkBox.DataAccess;
using LinkBox.BusinessObjects.Enums;
using Xunit;

namespace LinkBox.Tests;

public class DatabaseSmokeTests
{
    private const string ConnectionString = "Server=localhost;Database=LinkBoxDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    private LinkBoxDbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<LinkBoxDbContext>();
        optionsBuilder.UseSqlServer(ConnectionString);
        return new LinkBoxDbContext(optionsBuilder.Options);
    }

    [Fact]
    public async Task CanConnectToDatabase()
    {
        using var context = CreateDbContext();
        var canConnect = await context.Database.CanConnectAsync();
        Assert.True(canConnect, "Application must be able to connect to SQL Server database LinkBoxDb");
    }

    [Fact]
    public async Task SeededUsersExistInDatabase()
    {
        using var context = CreateDbContext();
        var users = await context.Users.AsNoTracking().ToListAsync();

        Assert.NotNull(users);
        Assert.True(users.Count >= 2, "Database must contain at least 2 seeded users");

        var adminUser = users.FirstOrDefault(u => u.Email == "admin@linkbox.com");
        Assert.NotNull(adminUser);
        Assert.Equal(UserRole.Admin, adminUser.Role);
        Assert.Equal("admin", adminUser.Username);

        var demoUser = users.FirstOrDefault(u => u.Email == "demo@linkbox.com");
        Assert.NotNull(demoUser);
        Assert.Equal(UserRole.User, demoUser.Role);
        Assert.Equal("demouser", demoUser.Username);
    }

    [Fact]
    public async Task SeededCategoriesExistInDatabase()
    {
        using var context = CreateDbContext();
        var categories = await context.Categories.AsNoTracking().ToListAsync();

        Assert.NotNull(categories);
        Assert.True(categories.Count >= 2, "Database must contain seeded categories");
        Assert.Contains(categories, c => c.Name == "Học lập trình");
        Assert.Contains(categories, c => c.Name == "Mẹo công nghệ");
    }

    [Fact]
    public async Task SeededTagsExistInDatabase()
    {
        using var context = CreateDbContext();
        var tags = await context.Tags.AsNoTracking().ToListAsync();

        Assert.NotNull(tags);
        Assert.True(tags.Count >= 4, "Database must contain seeded tags");
        Assert.Contains(tags, t => t.Name == "dotnet");
        Assert.Contains(tags, t => t.Name == "csharp");
        Assert.Contains(tags, t => t.Name == "webapi");
        Assert.Contains(tags, t => t.Name == "frontend");
    }
}

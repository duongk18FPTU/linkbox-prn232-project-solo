using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.DataAccess;
using LinkBox.DataAccess.DAOs;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LinkBox.Tests;

public class DashboardDaoTests
{
    private static readonly DateTime RangeStartUtc =
        new(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime RangeEndUtc =
        new(2026, 7, 27, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task UserStats_AggregateOnlyTheRequestedUsersData()
    {
        await using var database = await DashboardTestDatabase.CreateAsync();
        await SeedRepresentativeDataAsync(database.Context);
        var dao = new DashboardDAO(database.Context);

        var stats = await dao.GetUserStatsAsync(
            userId: 10,
            RangeStartUtc,
            RangeEndUtc);

        Assert.Equal(4, stats.TotalLinks);
        Assert.Equal(1, stats.TotalCategories);
        Assert.Equal(2, stats.TotalSharedBoxes);
        Assert.Equal(2, stats.TotalPublicLinks);
        Assert.Equal(1, stats.TotalLikesReceived);
        Assert.Equal(4, stats.LinksByPlatform.Sum(item => item.LinkCount));
        Assert.Equal(
            2,
            stats.LinksByPlatform.Single(
                item => item.Platform == nameof(Platform.GitHub)).LinkCount);
        Assert.Equal(7, stats.LinksByDay.Count);
        Assert.Equal(3, stats.LinksByDay.Sum(item => item.LinkCount));
        Assert.Equal(
            new[] { RangeStartUtc, RangeStartUtc.AddDays(6) },
            new[]
            {
                stats.LinksByDay.First().DateUtc,
                stats.LinksByDay.Last().DateUtc
            });

        var topCategory = Assert.Single(stats.TopCategories);
        Assert.Equal("Engineering", topCategory.CategoryName);
        Assert.Equal(2, topCategory.LinkCount);
        Assert.DoesNotContain(
            stats.TopCategories,
            category => category.CategoryName == "Other user category");
    }

    [Fact]
    public async Task UserStats_UserWithoutData_ReturnsSevenZeroFilledUtcDays()
    {
        await using var database = await DashboardTestDatabase.CreateAsync();
        var dao = new DashboardDAO(database.Context);

        var stats = await dao.GetUserStatsAsync(
            userId: 1,
            RangeStartUtc,
            RangeEndUtc);

        Assert.Equal(0, stats.TotalLinks);
        Assert.Equal(0, stats.TotalCategories);
        Assert.Equal(0, stats.TotalSharedBoxes);
        Assert.Empty(stats.LinksByPlatform);
        Assert.Empty(stats.TopCategories);
        Assert.Equal(7, stats.LinksByDay.Count);
        Assert.All(stats.LinksByDay, day => Assert.Equal(0, day.LinkCount));
        Assert.All(
            stats.LinksByDay,
            day => Assert.Equal(DateTimeKind.Utc, day.DateUtc.Kind));
    }

    [Fact]
    public async Task PublicStats_ExcludePrivateLinksAndPrivateOnlyTags()
    {
        await using var database = await DashboardTestDatabase.CreateAsync();
        await SeedRepresentativeDataAsync(database.Context);
        var dao = new DashboardDAO(database.Context);

        var stats = await dao.GetPublicStatsAsync();

        Assert.Equal(4, stats.TotalUsers);
        Assert.Equal(3, stats.TotalPublicLinks);
        Assert.Equal(2, stats.TotalPublicLikes);
        Assert.Equal(1, stats.TotalActiveTags);

        var trendingTag = Assert.Single(stats.TrendingTags);
        Assert.Equal("dotnet", trendingTag.TagName);
        Assert.Equal(2, trendingTag.PublicLinkCount);
        Assert.DoesNotContain(
            stats.TrendingTags,
            tag => tag.TagName == "private-only");

        Assert.Equal("an.nguyen", stats.TopContributors.First().Username);
        Assert.Equal(2, stats.TopContributors.First().PublicLinkCount);
        Assert.DoesNotContain(
            stats.TopContributors,
            contributor => contributor.Username == "admin");
    }

    [Fact]
    public async Task UserStats_LargeDataset_ReturnsCompleteDatabaseAggregates()
    {
        await using var database = await DashboardTestDatabase.CreateAsync();
        database.Context.Users.Add(new User
        {
            Id = 30,
            Email = "large.dataset@linkbox.test",
            Username = "large.dataset",
            PasswordHash = "test-hash",
            CreatedAt = RangeStartUtc
        });
        database.Context.Categories.Add(new Category
        {
            Id = 30,
            Name = "Large aggregate",
            UserId = 30,
            CreatedAt = RangeStartUtc
        });

        var links = Enumerable.Range(0, 1500)
            .Select(index => new Link
            {
                UserId = 30,
                CategoryId = 30,
                Url = $"https://example.test/resources/{index}",
                Title = $"Resource {index}",
                Platform = (Platform)(index % 6),
                Visibility = index % 2 == 0
                    ? Visibility.Public
                    : Visibility.Private,
                CreatedAt = RangeStartUtc.AddDays(index % 10)
            });
        database.Context.Links.AddRange(links);
        await database.Context.SaveChangesAsync();
        var dao = new DashboardDAO(database.Context);

        var stats = await dao.GetUserStatsAsync(
            userId: 30,
            RangeStartUtc,
            RangeEndUtc);

        Assert.Equal(1500, stats.TotalLinks);
        Assert.Equal(750, stats.TotalPublicLinks);
        Assert.Equal(1500, stats.LinksByPlatform.Sum(item => item.LinkCount));
        Assert.Equal(1050, stats.LinksByDay.Sum(item => item.LinkCount));
        Assert.Equal(1500, Assert.Single(stats.TopCategories).LinkCount);
    }

    private static async Task SeedRepresentativeDataAsync(
        LinkBoxDbContext context)
    {
        context.Users.AddRange(
            new User
            {
                Id = 10,
                Email = "an.nguyen@linkbox.test",
                Username = "an.nguyen",
                PasswordHash = "test-hash",
                CreatedAt = RangeStartUtc
            },
            new User
            {
                Id = 20,
                Email = "binh.tran@linkbox.test",
                Username = "binh.tran",
                PasswordHash = "test-hash",
                CreatedAt = RangeStartUtc
            });

        context.Categories.AddRange(
            new Category
            {
                Id = 10,
                Name = "Engineering",
                UserId = 10,
                CreatedAt = RangeStartUtc
            },
            new Category
            {
                Id = 20,
                Name = "Other user category",
                UserId = 20,
                CreatedAt = RangeStartUtc
            });

        context.Tags.Add(new Tag { Id = 11, Name = "private-only" });

        context.Links.AddRange(
            CreateLink(
                id: 10,
                userId: 10,
                categoryId: 10,
                Platform.YouTube,
                Visibility.Public,
                RangeStartUtc),
            CreateLink(
                id: 11,
                userId: 10,
                categoryId: 10,
                Platform.GitHub,
                Visibility.Private,
                RangeStartUtc.AddDays(2)),
            CreateLink(
                id: 12,
                userId: 10,
                categoryId: null,
                Platform.GitHub,
                Visibility.Public,
                RangeStartUtc.AddDays(6)),
            CreateLink(
                id: 13,
                userId: 10,
                categoryId: null,
                Platform.Other,
                Visibility.Private,
                RangeStartUtc.AddTicks(-1)),
            CreateLink(
                id: 20,
                userId: 20,
                categoryId: 20,
                Platform.YouTube,
                Visibility.Public,
                RangeStartUtc.AddDays(1)));

        context.LinkTags.AddRange(
            new LinkTag { LinkId = 10, TagId = 1 },
            new LinkTag { LinkId = 11, TagId = 11 },
            new LinkTag { LinkId = 20, TagId = 1 });

        context.Likes.AddRange(
            new Like
            {
                Id = 10,
                UserId = 20,
                LinkId = 10,
                CreatedAt = RangeStartUtc.AddDays(1)
            },
            new Like
            {
                Id = 11,
                UserId = 10,
                LinkId = 20,
                CreatedAt = RangeStartUtc.AddDays(2)
            });

        context.SharedBoxes.AddRange(
            new SharedBox
            {
                Id = 10,
                Name = "Owned by A",
                OwnerId = 10,
                CreatedAt = RangeStartUtc
            },
            new SharedBox
            {
                Id = 11,
                Name = "Joined by A",
                OwnerId = 20,
                CreatedAt = RangeStartUtc
            },
            new SharedBox
            {
                Id = 12,
                Name = "Unrelated",
                OwnerId = 20,
                CreatedAt = RangeStartUtc
            });
        context.SharedBoxMembers.Add(new SharedBoxMember
        {
            Id = 10,
            SharedBoxId = 11,
            UserId = 10,
            JoinedAt = RangeStartUtc
        });

        await context.SaveChangesAsync();
    }

    private static Link CreateLink(
        int id,
        int userId,
        int? categoryId,
        Platform platform,
        Visibility visibility,
        DateTime createdAt)
    {
        return new Link
        {
            Id = id,
            UserId = userId,
            CategoryId = categoryId,
            Url = $"https://example.test/links/{id}",
            Title = $"Link {id}",
            Platform = platform,
            Visibility = visibility,
            CreatedAt = createdAt
        };
    }

    private sealed class DashboardTestDatabase : IAsyncDisposable
    {
        private DashboardTestDatabase(
            SqliteConnection connection,
            LinkBoxDbContext context)
        {
            Connection = connection;
            Context = context;
        }

        private SqliteConnection Connection { get; }
        public LinkBoxDbContext Context { get; }

        public static async Task<DashboardTestDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<LinkBoxDbContext>()
                .UseSqlite(connection)
                .Options;
            var context = new LinkBoxDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return new DashboardTestDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }
}

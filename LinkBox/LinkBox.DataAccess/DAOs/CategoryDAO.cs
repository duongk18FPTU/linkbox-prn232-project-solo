using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess.DAOs;

/// <summary>
/// Projection DTO for Category list queries with link count.
/// Uses standard property setters for 100% reliable EF Core LINQ projection translation.
/// </summary>
public class CategoryWithCount
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int UserId { get; set; }
    public int LinkCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CategoryDAO : GenericDAO<Category>
{
    public CategoryDAO(LinkBoxDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Returns all categories for a user with their link counts.
    /// Uses a single SQL query (COUNT subquery) — does not load Link rows into memory.
    /// </summary>
    public async Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryWithCount
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                UserId = c.UserId,
                LinkCount = c.Links.Count,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetOwnedByIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(
                category => category.Id == id && category.UserId == userId,
                cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        int userId,
        string name,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(c => c.UserId == userId && c.Name == name);
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);
        return await query.AnyAsync(cancellationToken);
    }

    /// <summary>
    /// Nullifies CategoryId on all links belonging to a category before deletion
    /// so that links are preserved (DeleteBehavior.ClientSetNull requires manual handling).
    /// </summary>
    public async Task NullifyOwnedLinksAsync(
        int categoryId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        await Context.Links
            .Where(link =>
                link.CategoryId == categoryId
                && link.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    link => link.CategoryId,
                    (int?)null),
                cancellationToken);
    }
}

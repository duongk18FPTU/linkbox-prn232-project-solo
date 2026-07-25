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
    public async Task<List<CategoryWithCount>> GetByUserIdWithCountAsync(int userId)
    {
        return await DbSet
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
            .ToListAsync();
    }

    public async Task<Category?> GetByIdWithLinksAsync(int id)
    {
        return await DbSet
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsByNameAsync(int userId, string name, int? excludeId = null)
    {
        var query = DbSet.Where(c => c.UserId == userId && c.Name == name);
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    /// <summary>
    /// Nullifies CategoryId on all links belonging to a category before deletion
    /// so that links are preserved (DeleteBehavior.ClientSetNull requires manual handling).
    /// </summary>
    public async Task NullifyLinksAsync(int categoryId)
    {
        await Context.Links
            .Where(l => l.CategoryId == categoryId)
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.CategoryId, (int?)null));
    }
}

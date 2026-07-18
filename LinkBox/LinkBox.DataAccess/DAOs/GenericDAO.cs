using Microsoft.EntityFrameworkCore;

namespace LinkBox.DataAccess.DAOs;

public class GenericDAO<T> where T : class
{
    private readonly LinkBoxDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericDAO(LinkBoxDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<T> CreateAsync(T entity)
    {
        _dbSet.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    protected LinkBoxDbContext Context => _context;
    protected DbSet<T> DbSet => _dbSet;
}

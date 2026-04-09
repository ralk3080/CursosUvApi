using Application.Interfaces;
using Persistence.Context;

namespace Persistence.Repositories;

public class CategoriaRepository (ApplicationDbContext context) : ICategoryRepository
{
    public async Task AddAsync(Category category)
    {
        category.Active = true;
        await context.Category.AddAsync(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await GetByIdAsync(id);
        if (category is not null)
        {
            context.Category.Remove(category);
            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistAsync(int id) => await context.Category.AnyAsync(c => c.Id == id);

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
       var categories = await context.Category
            .Where(c=> c.Active)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return categories;
    }

    public async Task<Category?> GetByIdAsync(int id) 
        => await context.Category.FindAsync(id);

    public async Task UpdateAsync(Category category)
    {
        context.Category.Update(category);
        await context.SaveChangesAsync();
    }
}

using Application.Interfaces;
using Persistence.Context;

namespace Persistence.Repositories;

public class InstructorRepository(ApplicationDbContext context) : IInstructorRepository
{
    public async Task AddAsync(Instructor instructor)
    {
        await context.Instructor.AddAsync(instructor);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is not null)
        {
            context.Instructor.Remove(entity);
            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistAsync(int id) => await context.Instructor.AnyAsync(c => c.Id == id);

    public async Task<IEnumerable<Instructor>> GetAllAsync()
    {
        var entities = await context.Instructor
           .Where(c => c.Active)
           //.Include(c => c.Courses)
           .OrderBy(c => c.FirstName)
           .ToListAsync();
        return entities;
    }

    public async Task<Instructor?> GetByIdAsync(int id)
        => await context.Instructor.FindAsync(id);


    public async Task UpdateAsync(Instructor instructor)
    {
        context.Instructor.Update(instructor);
        await context.SaveChangesAsync();
    }
}

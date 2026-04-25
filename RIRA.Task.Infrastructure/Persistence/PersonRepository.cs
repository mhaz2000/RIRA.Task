using Microsoft.EntityFrameworkCore;
using RIRA.InterviewTask.Domain.Entities;
using RIRA.InterviewTask.Infrastructure.Data;
using RIRA.InterviewTask.Interfaces;

namespace RIRA.InterviewTask.Infrastructure.Persistence;

public class PersonRepository : IPersonRepository
{
    private readonly AppDbContext _context;

    public PersonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Person person)
    {
        await _context.People.AddAsync(person);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Person>> GetAllAsync()
        => await _context.People.AsNoTracking().ToListAsync();

    public async Task<Person?> GetByIdAsync(int id)
        => await _context.People.FindAsync(id);

    public async Task UpdateAsync(Person person)
    {
        _context.People.Update(person);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Person person)
    {
        _context.People.Remove(person);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsNationalCodeAsync(string nationalCode)
        => await _context.People.AnyAsync(x => x.NationalCode == nationalCode);
}

using RIRA.InterviewTask.Domain.Entities;

namespace RIRA.InterviewTask.Interfaces;

public interface IPersonRepository
{
    Task<Person?> GetByIdAsync(int id);
    Task<List<Person>> GetAllAsync();
    Task AddAsync(Person person);
    Task UpdateAsync(Person person);
    Task DeleteAsync(Person person);
    Task<bool> ExistsNationalCodeAsync(string nationalCode);
}

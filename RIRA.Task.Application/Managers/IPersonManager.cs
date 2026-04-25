using RIRA.InterviewTask.Domain.Entities;

namespace RIRA.InterviewTask.Application.Managers
{
    public interface IPersonManager
    {
        Task<Person> CreateAsync(string name, string lastName, string nationalCode, DateTime birthDate);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Person>> GetAllAsync();
        Task<Person?> GetByIdAsync(int id);
        Task<Person?> UpdateAsync(int id, string name, string lastName, string nationalCode, DateTime birthDate);
    }
}
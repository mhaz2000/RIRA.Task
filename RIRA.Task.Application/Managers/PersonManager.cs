using RIRA.InterviewTask.Domain.Entities;
using RIRA.InterviewTask.Interfaces;

namespace RIRA.InterviewTask.Application.Managers;

public class PersonManager : IPersonManager
{
    private readonly IPersonRepository _repository;

    public PersonManager(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<Person> CreateAsync(string name, string lastName,
        string nationalCode, DateTime birthDate)
    {
        if (await _repository.ExistsNationalCodeAsync(nationalCode))
            throw new Exception("NationalCode already exists");

        var person = new Person(name, lastName, nationalCode, birthDate);
        await _repository.AddAsync(person);

        return person;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person == null)
            return false;

        await _repository.DeleteAsync(person);
        return true;
    }

    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
    public async Task<Person?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Person?> UpdateAsync(int id, string name, string lastName, string nationalCode, DateTime birthDate)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person == null)
            return null;

        if (person.NationalCode != nationalCode)
        {
            if (await _repository.ExistsNationalCodeAsync(nationalCode))
                throw new Exception("NationalCode already exists");
        }

        person.Update(name, lastName, nationalCode, birthDate);

        await _repository.UpdateAsync(person);

        return person;
    }
}

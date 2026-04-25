namespace RIRA.InterviewTask.Domain.Entities;

public class Person
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string LastName { get; private set; }
    public string NationalCode { get; private set; }
    public DateTime BirthDate { get; private set; }

    private Person() { } // EF

    public Person(string name, string lastName, string nationalCode, DateTime birthDate)
    {
        Name = name;
        LastName = lastName;
        NationalCode = nationalCode;
        BirthDate = birthDate;
    }

    public void Update(string name, string lastName, string nationalCode, DateTime birthDate)
    {
        Name = name;
        LastName = lastName;
        NationalCode = nationalCode;
        BirthDate = birthDate;
    }
}
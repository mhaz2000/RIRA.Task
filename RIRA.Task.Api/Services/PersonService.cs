using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using RIRA.InterviewTask.Application.Managers;

namespace RIRA.InterviewTask.Api.Services
{
    public class PersonService : PersonGrpcService.PersonGrpcServiceBase
    {
        private readonly IPersonManager _personManager;

        public PersonService(IPersonManager personManager)
        {
            _personManager = personManager;
        }

        public override async Task<PersonModel> Create(PersonModel request, ServerCallContext context)
        {
            var person = await _personManager.CreateAsync(
                request.Name,
                request.LastName,
                request.NationalCode,
                request.BirthDate.ToDateTime());

            return new PersonModel
            {
                Id = person.Id,
                Name = person.Name,
                LastName = person.LastName,
                NationalCode = person.NationalCode
            };
        }


        public override async Task<PersonModel> GetById(PersonId request, ServerCallContext context)
        {
            var person = await _personManager.GetByIdAsync(request.Id);

            if (person == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Person not found"));

            return Map(person);
        }

        public override async Task<PersonList> GetAll(Empty request, ServerCallContext context)
        {
            var persons = await _personManager.GetAllAsync();

            var result = new PersonList();

            foreach (var p in persons)
            {
                result.People.Add(Map(p));
            }

            return result;
        }

        public override async Task<PersonModel> Update(PersonModel request, ServerCallContext context)
        {
            var person = await _personManager.UpdateAsync(
                request.Id,
                request.Name,
                request.LastName,
                request.NationalCode,
                request.BirthDate.ToDateTime());

            if (person == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Person not found"));

            return Map(person);
        }

        public override async Task<Empty> Delete(PersonId request, ServerCallContext context)
        {
            var deleted = await _personManager.DeleteAsync(request.Id);

            if (!deleted)
                throw new RpcException(new Status(StatusCode.NotFound, "Person not found"));

            return new Empty();
        }

        private PersonModel Map(dynamic person)
        {
            return new PersonModel
            {
                Id = person.Id,
                Name = person.Name,
                LastName = person.LastName,
                NationalCode = person.NationalCode,
                BirthDate = Timestamp.FromDateTime(person.BirthDate.ToUniversalTime())
            };
        }
    }
}

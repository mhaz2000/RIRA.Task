# Person gRPC Service

## Overview
This project is a .NET gRPC CRUD service for managing a Person entity using Protocol Buffers (Protobuf) instead of REST.  
The implementation follows a clean layered architecture and uses EF Core InMemory for persistence so the project can run without installing a database.

The service exposes CRUD operations via gRPC and communicates using Protocol Buffers for efficient binary serialization.

---

## Technologies Used

- .NET 8
- gRPC
- Protocol Buffers (Protobuf)
- Entity Framework Core
- EF Core InMemory Provider
- Clean Architecture

---

## Project Structure

The solution is divided into several layers:

PersonService.Api  
Contains the gRPC endpoints and service implementations.

PersonService.Application  
Contains business logic and managers.

PersonService.Domain  
Contains domain entities and core models.

PersonService.Infrastructure  
Contains database context and repository implementations.

---

## Person Model

The system manages the following fields:

- Id
- Name
- LastName
- NationalCode
- BirthDate

Example Protobuf model:

```
message PersonModel {
  int32 id = 1;
  string name = 2;
  string lastName = 3;
  string nationalCode = 4;
  google.protobuf.Timestamp birthDate = 5;
}
```
---

## gRPC Service Contract

The service exposes the following RPC operations:

Create – Create a new person  
GetById – Retrieve a person by Id  
GetAll – Retrieve all persons  
Update – Update an existing person  
Delete – Delete a person  

Example service definition:
```
service PersonGrpcService {
  rpc Create (PersonModel) returns (PersonModel);
  rpc GetById (PersonId) returns (PersonModel);
  rpc GetAll (google.protobuf.Empty) returns (PersonList);
  rpc Update (PersonModel) returns (PersonModel);
  rpc Delete (PersonId) returns (google.protobuf.Empty);
}
```
---

## Running the Project

1. Restore dependencies

dotnet restore

2. Run the project

dotnet run

The gRPC server will start at:

https://localhost:5001

---

## Database Configuration

The project uses EF Core InMemory Database.

Example configuration:
```
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AppDb"));
```
This allows the application to run without requiring SQL Server or another database.

---

## Error Handling Strategy

To ensure reliability the service uses several error handling approaches.

1. gRPC Status Codes

Errors are returned using RpcException with appropriate StatusCode values.

Examples:
- NotFound
- AlreadyExists
- InvalidArgument
- Internal

Example:

```
throw new RpcException(
    new Status(StatusCode.NotFound, "Person not found"));
```

2. Global Exception Handling

A gRPC Interceptor can be used to handle unexpected exceptions globally and convert them to standard gRPC responses.

Example:

```
public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
    TRequest request,
    ServerCallContext context,
    UnaryServerMethod<TRequest, TResponse> next)
{
    try
    {
        return await next(request, context);
    }
    catch (Exception ex)
    {
        throw new RpcException(new Status(StatusCode.Internal, ex.Message));
    }
}
```

3. Logging

Errors should be logged using .NET logging libraries such as:

- Serilog
- NLog
- Microsoft.Extensions.Logging

---

## Summary

This project demonstrates how to implement a gRPC-based CRUD service using Protocol Buffers, EF Core InMemory and Clean Architecture.

Key benefits:

- High performance binary communication using Protobuf
- Strongly typed service contracts
- Clear separation of concerns
- Easy testing without external database dependencies

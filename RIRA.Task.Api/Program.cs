using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using RIRA.InterviewTask.Api;
using RIRA.InterviewTask.Api.Interceptors;
using RIRA.InterviewTask.Api.Services;
using RIRA.InterviewTask.Application.Managers;
using RIRA.InterviewTask.Infrastructure.Data;
using RIRA.InterviewTask.Infrastructure.Persistence;
using RIRA.InterviewTask.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, o =>
    {
        o.Protocols = HttpProtocols.Http2;
        o.UseHttps();
    });
});

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("AppDb");
});

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonManager,PersonManager>();

builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<GrpcExceptionInterceptor>();
});

var app = builder.Build();

app.MapGrpcService<PersonService>();

app.UseAuthorization();

app.MapControllers();

app.Run();

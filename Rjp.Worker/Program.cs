using Rjp.Application;
using Rjp.Application.Abstractions;
using Rjp.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Rjp.Worker.Worker>();
builder.Services.AddScoped<IJobRepository, InMemoryJobRepository>();
builder.Services.AddScoped<EnqueueJob>();
var host = builder.Build();
host.Run();
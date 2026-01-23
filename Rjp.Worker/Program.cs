using Rjp.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Rjp.Worker.Worker>();

var host = builder.Build();
host.Run();
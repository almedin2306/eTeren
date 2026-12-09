using eTeren.Model.Options;
using eTeren.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(RabbitMqOptions.FromConfiguration(builder.Configuration));
builder.Services.AddHostedService<RabbitMqConnectionService>();

var host = builder.Build();
host.Run();

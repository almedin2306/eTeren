using eTeren.Model.Options;
using eTeren.Services.Files;
using eTeren.Services.Messaging;
using eTeren.Worker.Consumers;
using eTeren.Worker.Email;
using eTeren.Worker.Ml;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(RabbitMqOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton(FileStorageOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton(MlOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton(SmtpOptions.FromConfiguration(builder.Configuration));

builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<FileStorage>();
builder.Services.AddSingleton<SpeciesClassifier>();
builder.Services.AddSingleton<SmtpEmailSender>();
builder.Services.AddHostedService<SpeciesPredictionConsumer>();
builder.Services.AddHostedService<EmailConsumer>();

var host = builder.Build();
host.Run();

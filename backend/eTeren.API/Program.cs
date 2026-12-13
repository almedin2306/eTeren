using eTeren.API.Middleware;
using eTeren.Database;
using eTeren.Database.Seed;
using eTeren.Model.Options;
using eTeren.Services.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var databaseOptions = DatabaseOptions.FromConfiguration(builder.Configuration);
builder.Services.AddDbContext<ETerenDbContext>(options => options.UseSqlServer(databaseOptions.ConnectionString));
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.AddSingleton(RabbitMqOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "eTeren API", Version = "v1" }));
builder.Services.AddHealthChecks().AddDbContextCheck<ETerenDbContext>("database");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(CancellationToken.None);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

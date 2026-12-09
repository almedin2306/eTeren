using eTeren.API.Health;
using eTeren.API.Middleware;
using eTeren.Model.Options;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(DatabaseOptions.FromConfiguration(builder.Configuration));

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "eTeren API", Version = "v1" }));
builder.Services.AddHealthChecks().AddCheck<SqlServerHealthCheck>("sqlserver");

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

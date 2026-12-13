using eTeren.API.Auth;
using eTeren.API.Errors;
using eTeren.API.Middleware;
using eTeren.Database;
using eTeren.Database.Seed;
using eTeren.Model.Options;
using eTeren.Services.Auth;
using eTeren.Services.Catalogue;
using eTeren.Services.Files;
using eTeren.Services.Messaging;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var databaseOptions = DatabaseOptions.FromConfiguration(builder.Configuration);
builder.Services.AddDbContext<ETerenDbContext>(options => options.UseSqlServer(databaseOptions.ConnectionString));
builder.Services.AddScoped<SpeciesSeeder>();
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.AddSingleton(FileStorageOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton<FileStorage>();

builder.Services.AddSingleton(RabbitMqOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();

var jwtOptions = JwtOptions.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton(PasswordResetOptions.FromConfiguration(builder.Configuration));
builder.Services.AddJwtAuthentication(jwtOptions);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<SessionValidator>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddReferenceServices();
builder.Services.AddScoped<SpeciesService>();
builder.Services.AddScoped<SpeciesImageService>();

builder.Services
    // Validation errors use the JSON field names (camelCase), so the client can match them to its form fields.
    .AddControllers(options => options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidationErrorResponseFactory.Create);
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "eTeren API", Version = "v1" });
    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the accessToken returned by POST /api/auth/login.",
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = [],
    });
});
builder.Services.AddHealthChecks().AddDbContextCheck<ETerenDbContext>("database");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(CancellationToken.None);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

await app.RunAsync();

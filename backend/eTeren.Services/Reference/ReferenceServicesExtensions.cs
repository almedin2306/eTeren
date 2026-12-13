using Microsoft.Extensions.DependencyInjection;

namespace eTeren.Services.Reference;

public static class ReferenceServicesExtensions
{
    public static IServiceCollection AddReferenceServices(this IServiceCollection services) => services
        .AddMemoryCache(options => options.SizeLimit = ReferenceCache.MaxEntries)
        .AddSingleton<ReferenceCache>()
        .AddScoped<CountryService>()
        .AddScoped<CityService>()
        .AddScoped<CategoryService>()
        .AddScoped<SubcategoryService>()
        .AddScoped<FamilyService>()
        .AddScoped<GenusService>()
        .AddScoped<HabitatService>()
        .AddScoped<SexService>()
        .AddScoped<LifeStageService>()
        .AddScoped<ObservationMethodService>()
        .AddScoped<OccupationService>()
        .AddScoped<TripDifficultyService>();
}

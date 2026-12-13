using System.Linq.Expressions;
using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Reference;

public sealed class CityService(ETerenDbContext db, ReferenceCache cache)
    : ChildReferenceService<City, Country, CityResponse, CitySearch, CityRequest>(db, cache)
{
    protected override string EntityName => "city";

    protected override string ParentName => "country";

    protected override string ParentField => nameof(CityRequest.CountryId);

    protected override Expression<Func<City, CityResponse>> ToResponse =>
        city => new CityResponse(city.Id, city.Name, city.CountryId, city.Country.Name, city.Latitude, city.Longitude);

    protected override int GetParentId(CityRequest request) => request.CountryId;

    protected override int? GetParentId(CitySearch search) => search.CountryId;

    protected override Expression<Func<City, bool>> HasParent(int parentId) => city => city.CountryId == parentId;

    protected override void Map(CityRequest request, City entity)
    {
        base.Map(request, entity);
        entity.CountryId = request.CountryId;

        // Both are required, so the request was refused earlier if one of them is missing.
        entity.Latitude = request.Latitude!.Value;
        entity.Longitude = request.Longitude!.Value;
    }

    protected override async Task<IReadOnlyList<RecordUsage>> GetUsagesAsync(int id, CancellationToken cancellationToken) =>
    [
        new(await Db.Users.CountAsync(e => e.CityId == id, cancellationToken), "user", "users"),
        new(await Db.Observations.CountAsync(e => e.CityId == id, cancellationToken), "observation", "observations"),
        new(await Db.FieldTrips.CountAsync(e => e.CityId == id, cancellationToken), "field trip", "field trips"),
    ];
}

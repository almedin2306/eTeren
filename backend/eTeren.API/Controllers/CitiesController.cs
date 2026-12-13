using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/cities")]
public sealed class CitiesController(CityService service)
    : ReferenceController<CityResponse, CitySearch, CityRequest>(service);

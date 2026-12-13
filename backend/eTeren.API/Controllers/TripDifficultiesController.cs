using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/trip-difficulties")]
public sealed class TripDifficultiesController(TripDifficultyService service)
    : ReferenceController<ReferenceResponse, ReferenceSearch, ReferenceRequest>(service);

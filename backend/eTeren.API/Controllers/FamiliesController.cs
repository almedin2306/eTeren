using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/families")]
public sealed class FamiliesController(FamilyService service)
    : ReferenceController<FamilyResponse, FamilySearch, FamilyRequest>(service);

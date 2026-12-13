using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/life-stages")]
public sealed class LifeStagesController(LifeStageService service)
    : ReferenceController<ReferenceResponse, ReferenceSearch, ReferenceRequest>(service);

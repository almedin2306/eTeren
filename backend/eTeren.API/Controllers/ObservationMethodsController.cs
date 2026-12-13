using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/observation-methods")]
public sealed class ObservationMethodsController(ObservationMethodService service)
    : ReferenceController<ReferenceResponse, ReferenceSearch, ReferenceRequest>(service);

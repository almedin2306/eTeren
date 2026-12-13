using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

/// <summary>List and details, open to every logged-in user: forms in both apps fill their dropdowns from here.</summary>
[ApiController]
[Authorize]
public abstract class ReadController<TResponse, TDetails, TSearch, TRequest>(
    ICrudService<TResponse, TDetails, TSearch, TRequest> service)
    : ControllerBase
    where TSearch : BaseSearch
{
    protected ICrudService<TResponse, TDetails, TSearch, TRequest> Service { get; } = service;

    // The parameter must not be called "search": the binder would take ?search=... as a prefix and skip every filter.
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TResponse>>> GetPage([FromQuery] TSearch parameters,
        CancellationToken cancellationToken) =>
        Ok(await Service.GetPageAsync(parameters, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DetailsResponse<TDetails>>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await Service.GetByIdAsync(id, cancellationToken));
}

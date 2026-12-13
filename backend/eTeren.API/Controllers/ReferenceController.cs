using eTeren.Model.Constants;
using eTeren.Model.Search;
using eTeren.Services.Crud;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

/// <summary>Adds the write operations of a reference table, which only an admin may use.</summary>
public abstract class ReferenceController<TResponse, TSearch, TRequest>(
    ICrudService<TResponse, TResponse, TSearch, TRequest> service)
    : ReadController<TResponse, TResponse, TSearch, TRequest>(service)
    where TSearch : BaseSearch
{
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TResponse>> Create(TRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await Service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TResponse>> Update(int id, TRequest request, CancellationToken cancellationToken) =>
        Ok(await Service.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await Service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

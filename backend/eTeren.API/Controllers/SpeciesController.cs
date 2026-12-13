using eTeren.Model.Constants;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Catalogue;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/species")]
public sealed class SpeciesController(SpeciesService service)
    : ReadController<SpeciesResponse, SpeciesDetailsResponse, SpeciesSearch, SpeciesRequest>(service)
{
    [HttpPost]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType<SpeciesDetailsResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SpeciesDetailsResponse>> Create(SpeciesRequest request,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await Service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    public async Task<ActionResult<SpeciesDetailsResponse>> Update(int id, SpeciesRequest request,
        CancellationToken cancellationToken) =>
        Ok(await Service.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await Service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

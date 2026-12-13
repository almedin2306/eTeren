using eTeren.Model.Constants;
using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

/// <summary>
/// Not a ReferenceController: a researcher may also add a genus, because the species form offers it. Roles on an
/// overridden action would be added to the inherited ones and not replace them, so the write actions are written here.
/// </summary>
[Route("api/genera")]
public sealed class GeneraController(GenusService service)
    : ReadController<GenusResponse, GenusResponse, GenusSearch, GenusRequest>(service)
{
    [HttpPost]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType<GenusResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<GenusResponse>> Create(GenusRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await Service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<GenusResponse>> Update(int id, GenusRequest request,
        CancellationToken cancellationToken) =>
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

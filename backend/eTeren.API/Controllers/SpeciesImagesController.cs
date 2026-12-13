using System.ComponentModel.DataAnnotations;
using eTeren.Model.Constants;
using eTeren.Model.Responses;
using eTeren.Services.Catalogue;
using eTeren.Services.Files;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace eTeren.API.Controllers;

[ApiController]
[Authorize]
[Route("api/species/{speciesId:int}/images")]
public sealed class SpeciesImagesController(SpeciesImageService service) : ControllerBase
{
    private const int CacheSeconds = 3600;

    /// <summary>The image file. A client may keep it for an hour and then asks with the ETag whether it changed.</summary>
    [HttpGet("{imageId:int}")]
    [ResponseCache(Duration = CacheSeconds, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Get(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        var file = await service.OpenAsync(speciesId, imageId, cancellationToken);
        return File(file.Content, file.ContentType, lastModified: null, new EntityTagHeaderValue($"\"{file.Name}\""));
    }

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType<SpeciesImageResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SpeciesImageResponse>> Add(int speciesId,
        [Required(ErrorMessage = ValidationRules.ImageMessage)] IFormFile? file, CancellationToken cancellationToken)
    {
        await using var content = file!.OpenReadStream();
        var image = await service.AddAsync(speciesId, new FileUpload(content, file.ContentType, file.Length), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, image);
    }

    [HttpPut("{imageId:int}/main")]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetMain(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        await service.SetMainAsync(speciesId, imageId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{imageId:int}")]
    [Authorize(Roles = Roles.AdminOrResearcher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(speciesId, imageId, cancellationToken);
        return NoContent();
    }
}

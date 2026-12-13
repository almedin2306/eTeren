using eTeren.Database;
using eTeren.Database.Entities;
using eTeren.Model.Constants;
using eTeren.Model.Exceptions;
using eTeren.Model.Responses;
using eTeren.Services.Files;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Catalogue;

/// <summary>
/// Images of a species. While a species has images exactly one is the main one: the first upload becomes main, and when
/// the main image is deleted the oldest remaining one takes its place.
/// </summary>
public sealed class SpeciesImageService(ETerenDbContext db, FileStorage storage)
{
    // The name of the multipart field, so the client can show the message under the upload control.
    private const string FileField = "file";

    public async Task<StoredFile> OpenAsync(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        var path = await db.SpeciesImages
            .Where(i => i.Id == imageId && i.SpeciesId == speciesId)
            .Select(i => i.Path)
            .SingleOrDefaultAsync(cancellationToken) ?? throw ImageNotFound();

        return new StoredFile(storage.OpenRead(path), ImageFormat.FromPath(path).ContentType, Path.GetFileName(path));
    }

    public async Task<SpeciesImageResponse> AddAsync(int speciesId, FileUpload upload, CancellationToken cancellationToken)
    {
        var format = await ImageFormat.DetectAsync(upload, FileField, cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await LockSpeciesAsync(speciesId, cancellationToken);

        var imageCount = await db.SpeciesImages.CountAsync(i => i.SpeciesId == speciesId, cancellationToken);
        if (imageCount >= ValidationRules.SpeciesMaxImages)
        {
            throw new ValidationException(FileField,
                $"A species can have at most {ValidationRules.SpeciesMaxImages} images. Delete one to add another.");
        }

        var path = await storage.SaveAsync(StorageFolders.Species, format.Extension, upload.Content, cancellationToken);
        try
        {
            var image = new SpeciesImage { SpeciesId = speciesId, Path = path, IsMain = imageCount == 0 };
            db.SpeciesImages.Add(image);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new SpeciesImageResponse(image.Id, image.IsMain);
        }
        catch
        {
            storage.Delete(path);
            throw;
        }
    }

    public async Task SetMainAsync(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await LockSpeciesAsync(speciesId, cancellationToken);
        await FindAsync(speciesId, imageId, cancellationToken);

        // One UPDATE for all images of the species, so the old main image is never unmarked without a new one.
        await db.SpeciesImages
            .Where(i => i.SpeciesId == speciesId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(i => i.IsMain, i => i.Id == imageId), cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteAsync(int speciesId, int imageId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await LockSpeciesAsync(speciesId, cancellationToken);

        var image = await FindAsync(speciesId, imageId, cancellationToken);
        db.SpeciesImages.Remove(image);
        await db.SaveChangesAsync(cancellationToken);

        if (image.IsMain)
        {
            var next = await db.SpeciesImages
                .Where(i => i.SpeciesId == speciesId)
                .OrderBy(i => i.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (next is not null)
            {
                next.IsMain = true;
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);

        // Last, because a deleted file cannot be rolled back.
        storage.Delete(image.Path);
    }

    // Holds the species row until the transaction ends, so changes to the images of one species run one after another
    // and two simultaneous uploads cannot both become main or exceed the limit.
    private async Task LockSpeciesAsync(int speciesId, CancellationToken cancellationToken)
    {
        var species = await db.Species
            .FromSql($"SELECT * FROM Species WITH (UPDLOCK) WHERE Id = {speciesId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (species.Count == 0)
        {
            throw new NotFoundException("This species does not exist. It may have been deleted.");
        }
    }

    private async Task<SpeciesImage> FindAsync(int speciesId, int imageId, CancellationToken cancellationToken) =>
        await db.SpeciesImages.SingleOrDefaultAsync(i => i.Id == imageId && i.SpeciesId == speciesId, cancellationToken)
        ?? throw ImageNotFound();

    private static NotFoundException ImageNotFound() => new("This image does not exist. It may have been deleted.");
}

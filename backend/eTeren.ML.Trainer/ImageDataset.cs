using eTeren.Model.Ml;

namespace eTeren.ML.Trainer;

/// <summary>
/// Reads the training photos: one sub-folder per species, named by its scientific name, holding JPEG or PNG files.
/// </summary>
public static class ImageDataset
{
    private const int MinimumClassCount = 2;

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png",
    };

    public static IReadOnlyList<SpeciesImageInput> Load(string dataFolder)
    {
        if (!Directory.Exists(dataFolder))
        {
            throw new DirectoryNotFoundException($"Data folder '{dataFolder}' does not exist.");
        }

        var images = new List<SpeciesImageInput>();
        foreach (var classFolder in Directory.GetDirectories(dataFolder).Order(StringComparer.Ordinal))
        {
            var label = Path.GetFileName(classFolder);
            var files = Directory.EnumerateFiles(classFolder)
                .Where(file => ImageExtensions.Contains(Path.GetExtension(file)))
                .Order(StringComparer.Ordinal)
                .ToList();

            Console.WriteLine($"{label}: {files.Count} images");
            images.AddRange(files.Select(file => new SpeciesImageInput { Image = File.ReadAllBytes(file), Label = label }));
        }

        var classCount = images.Select(image => image.Label).Distinct().Count();
        if (classCount < MinimumClassCount)
        {
            throw new InvalidOperationException(
                $"Found {classCount} species with images in '{dataFolder}'; at least {MinimumClassCount} are needed.");
        }

        return images;
    }
}

namespace eTeren.Model.Ml;

/// <summary>
/// One row the species model reads. Property names are the model's column names, so the Trainer and the
/// Worker must use this same class. <see cref="Label"/> is the scientific name when training and empty when
/// predicting.
/// </summary>
public sealed class SpeciesImageInput
{
    public byte[] Image { get; set; } = [];
    public string Label { get; set; } = string.Empty;
}

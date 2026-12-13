namespace eTeren.Model.Ml;

/// <summary>
/// The model's answer for one image: a probability per class, in the order of the model's class list.
/// </summary>
public sealed class SpeciesImageOutput
{
    public float[] Score { get; set; } = [];
}

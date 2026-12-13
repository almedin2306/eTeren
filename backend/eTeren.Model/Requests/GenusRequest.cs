using System.ComponentModel.DataAnnotations;

namespace eTeren.Model.Requests;

public sealed class GenusRequest : ReferenceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a family from the list.")]
    public int FamilyId { get; init; }
}

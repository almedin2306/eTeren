using System.ComponentModel.DataAnnotations;

namespace eTeren.Model.Requests;

public sealed class FamilyRequest : ReferenceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a subcategory from the list.")]
    public int SubcategoryId { get; init; }
}

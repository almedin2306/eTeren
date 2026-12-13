using System.ComponentModel.DataAnnotations;

namespace eTeren.Model.Requests;

public sealed class SubcategoryRequest : ReferenceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a category from the list.")]
    public int CategoryId { get; init; }
}

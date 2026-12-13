namespace eTeren.Model.Responses;

// DeleteBlockedReason is null when the record can be deleted; otherwise the client disables Delete and shows it.
public sealed record DetailsResponse<T>(T Item, string? DeleteBlockedReason);

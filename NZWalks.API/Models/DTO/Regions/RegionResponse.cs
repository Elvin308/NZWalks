namespace NZWalks.API.Models.DTO.Regions
{
    public record RegionResponse(
        Guid Id,
        string Name,
        string Code,
        string? RegionImageUrl
    );
}

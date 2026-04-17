namespace NZWalks.API.Models.DTO.Regions
{
    public record UpdateRegionRequest(
        string Name, 
        string Code, 
        string? RegionImageUrl
    );
}

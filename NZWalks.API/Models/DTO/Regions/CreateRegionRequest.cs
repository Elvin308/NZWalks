namespace NZWalks.API.Models.DTO.Regions
{
    public record CreateRegionRequest(
        string Name, 
        string Code, 
        string? RegionImageUrl
    );
}

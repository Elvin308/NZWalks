using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.DTO.Regions;

namespace NZWalks.API.Mappings
{
    public static class RegionMapper
    {
        public static RegionResponse ToReponse(this Region region)
        {
            return new RegionResponse(
                region.Id,
                region.Name,
                region.Code,
                region.RegionImageUrl
            );
        }

        public static List<RegionResponse> ToResponseList(this IEnumerable<Region> regions)
        {
            var regionList = new List<RegionResponse>();
            regionList = regions.Select(r => r.ToReponse()).ToList();
            return regionList;
        }

        public static Region ToEntity(this CreateRegionRequest request)
        {
            return new Region
            {
                Code = request.Code,
                Name = request.Name,
                RegionImageUrl = request.RegionImageUrl
            };
        }

        public static Region ToEntity(this UpdateRegionRequest request)
        {
            return new Region
            {
                Code = request.Code,
                Name = request.Name,
                RegionImageUrl = request.RegionImageUrl
            };
        }
    }
}

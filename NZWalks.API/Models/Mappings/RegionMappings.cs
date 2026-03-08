using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Models.Mappings
{
    public static class RegionMappings
    {
        public static RegionDTO ToDTO(this Region region)
        {
            return new RegionDTO
            {
                Id = region.Id,
                Name = region.Name,
                Code = region.Code,
                RegionImageUrl = region.RegionImageUrl
            };
        }

        public static List<RegionDTO> ToDTO(this IEnumerable<Region> regions)
        {
            var regionList = new List<RegionDTO>();
            foreach (var region in regions)
            {
                regionList.Add(region.ToDTO());
            }

            return regionList;
        }

        public static Region ToDM(this RegionDTO region)
        {
            return new Region
            {
                Code = region.Code,
                Name = region.Name,
                RegionImageUrl = region.RegionImageUrl
            };
        }


        public static Region ToDM(this AddRegionRequestDTO request)
        {
            return new Region
            {
                Code = request.Code,
                Name = request.Name,
                RegionImageUrl = request.RegionImageUrl
            };
        }

        public static Region ToDM(this UpdateRegionRequestDTO request)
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

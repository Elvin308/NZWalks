using Azure.Core;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Repositories
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NZWalks_DBContext _context;

        public RegionRepository(NZWalks_DBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Region>> GetAllAsync()
        {
            return await _context.Regions.ToListAsync();
        }

        public async Task<Region?> GetByIdAsync(Guid id)
        {
            return await _context.Regions.Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Region> CreateAsync(Region region)
        {
            await _context.Regions.AddAsync(region);
            await _context.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> UpdateAsync(Guid id, Region region)
        {
            var foundRegion = await _context.Regions.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (foundRegion is null) return null;

            foundRegion.Code = region.Code;
            foundRegion.Name = region.Name;
            foundRegion.RegionImageUrl = region.RegionImageUrl;

            await _context.SaveChangesAsync();

            return foundRegion;
        }

        public async Task<Region?> DeleteAsync(Guid id)
        {
            var foundRegion = await _context.Regions.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (foundRegion is null) return null;

            _context.Regions.Remove(foundRegion);
            await _context.SaveChangesAsync();
            return foundRegion;
        }
    }
}

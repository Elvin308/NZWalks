using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.Mappings;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {

        private readonly NZWalks_DBContext _context;

        public RegionsController(NZWalks_DBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var regions = _context.Regions.ToList();

            var regionDTO = new List<RegionDTO>();
            foreach(var region in regions)
            {
                regionDTO.Add(region.ToDTO());
            }

            return Ok(regionDTO);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public IActionResult GetById([FromRoute] Guid id)
        {
            var region = _context.Regions.Where(x => x.Id == id).FirstOrDefault();

            if(region is null) return NotFound();

            return Ok(region.ToDTO());
        }

        [HttpPost]
        public IActionResult CreateRegion([FromBody] AddRegionRequestDTO request)
        {
            if(request == null) return BadRequest();

            var regionDM = request.ToDM();

            _context.Regions.Add(regionDM);
            _context.SaveChanges();

            var regionDTO = regionDM.ToDTO();

            return CreatedAtAction(nameof(GetById), new { id = regionDTO.Id }, regionDTO);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public IActionResult UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionRequestDTO request)
        {
            var regionDM = _context.Regions.Where(x => x.Id == id).FirstOrDefault();
            if (regionDM is null) return NotFound();

            request.UpdateDM(regionDM);

            _context.Regions.Update(regionDM);
            _context.SaveChanges();

            var regionDTO = regionDM.ToDTO();

            return Ok(regionDTO);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public IActionResult DeleteRegion([FromRoute] Guid id)
        {
            var regionDM = _context.Regions.Where(x => x.Id == id).FirstOrDefault();
            if (regionDM is null) return NotFound();

            _context.Regions.Remove(regionDM);
            _context.SaveChanges();

            var regionDTO = regionDM.ToDTO();

            return Ok(regionDTO);
        }

    }
}

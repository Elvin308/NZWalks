using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.Mappings;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {

        private readonly IRegionRepository _regionRepository;

        public RegionsController(IRegionRepository regionRepository)
        {
            _regionRepository = regionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var regions = await _regionRepository.GetAllAsync();
            var regionDTO = regions.ToDTO();
            return Ok(regionDTO);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task <IActionResult> GetById([FromRoute] Guid id)
        {
            var region = await _regionRepository.GetByIdAsync(id);
            if(region is null) return NotFound();
            return Ok(region.ToDTO());
        }

        [HttpPost]
        public async Task <IActionResult> CreateRegion([FromBody] AddRegionRequestDTO request)
        {
            if(request == null) return BadRequest();

            var regionDM = request.ToDM();
            regionDM = await _regionRepository.CreateAsync(regionDM);
            var regionDTO = regionDM.ToDTO();

            return CreatedAtAction(nameof(GetById), new { id = regionDTO.Id }, regionDTO);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task <IActionResult> UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionRequestDTO request)
        {
            var regionDM = await _regionRepository.UpdateAsync(id, request.ToDM());

            if(regionDM is null) return NotFound();

            var regionDTO = regionDM.ToDTO();

            return Ok(regionDTO);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task <IActionResult> DeleteRegion([FromRoute] Guid id)
        {
            var regionDM = await _regionRepository.DeleteAsync(id);
            if(regionDM is null) return NotFound();

            var regionDTO = regionDM.ToDTO();

            return Ok(regionDTO);
        }

    }
}

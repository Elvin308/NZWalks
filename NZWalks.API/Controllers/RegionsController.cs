using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Mappings;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.DTO.Regions;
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
            return Ok(regions.ToResponseList());
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task <IActionResult> GetById([FromRoute] Guid id)
        {
            var region = await _regionRepository.GetByIdAsync(id);
            if(region is null) return NotFound();
            return Ok(region.ToReponse());
        }

        [HttpPost]
        public async Task <IActionResult> CreateRegion([FromBody] CreateRegionRequest request)
        {
            if(request == null) return BadRequest();

            var regionEntity = request.ToEntity();
            regionEntity = await _regionRepository.CreateAsync(regionEntity);
            var regionResponse = regionEntity.ToReponse();

            return CreatedAtAction(nameof(GetById), new { id = regionResponse.Id }, regionResponse);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task <IActionResult> UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionRequest request)
        {
            var regionEntity = await _regionRepository.UpdateAsync(id, request.ToEntity());

            if(regionEntity is null) return NotFound();

            var regionResponse = regionEntity.ToReponse();

            return Ok(regionResponse);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task <IActionResult> DeleteRegion([FromRoute] Guid id)
        {
            var regionEntity = await _regionRepository.DeleteAsync(id);
            if(regionEntity is null) return NotFound();

            return Ok(regionEntity.ToReponse());
        }

    }
}

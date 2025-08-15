using Microsoft.AspNetCore.Mvc;
using CMR_API.Models;
using CMR_API.Models.DTOs;
using CMR_API.Interfaces;
using System.Threading.Tasks;

namespace CMR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeatureController : ControllerBase
    {
        private readonly IFeatureRepository _featureRepository;
        public FeatureController(IFeatureRepository featureRepository)
        {
            _featureRepository = featureRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _featureRepository.GetAllAsync());
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var feature = await _featureRepository.GetByIdAsync(id);
            if (feature == null) return NotFound();
            return Ok(feature);
        }
        
        [HttpGet("module/{moduleId}")]
        public async Task<IActionResult> GetByModuleId(string moduleId) => Ok(await _featureRepository.GetByModuleIdAsync(moduleId));
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateFeatureDto createDto)
        {
            var feature = new Feature
            {
                FeatureName = createDto.FeatureName,
                FeatureCode = createDto.FeatureCode,
                ModuleId = createDto.ModuleId
            };
            var created = await _featureRepository.CreateAsync(feature);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateFeatureDto updateDto)
        {
            var feature = new Feature
            {
                Id = id,
                FeatureName = updateDto.FeatureName,
                FeatureCode = updateDto.FeatureCode,
                ModuleId = updateDto.ModuleId
            };
            await _featureRepository.UpdateAsync(id, feature);
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _featureRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using CMR_API.Models;
using CMR_API.Models.DTOs;
using CMR_API.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CMR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleRepository;
        public RoleController(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _roleRepository.GetAllAsync());
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDto createDto)
        {
            var role = new Role
            {
                Name = createDto.Name,
                Description = createDto.Description,
                FeatureIds = createDto.FeatureIds ?? new List<string>()
            };
            var created = await _roleRepository.CreateAsync(role);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateRoleDto updateDto)
        {
            var role = new Role
            {
                Id = id,
                Name = updateDto.Name,
                Description = updateDto.Description,
                FeatureIds = updateDto.FeatureIds ?? new List<string>()
            };
            await _roleRepository.UpdateAsync(id, role);
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _roleRepository.DeleteAsync(id);
            return NoContent();
        }
        
        [HttpPost("{id}/assign-features")]
        public async Task<IActionResult> AssignFeatures(string id, [FromBody] List<string> featureIds)
        {
            await _roleRepository.AssignFeaturesAsync(id, featureIds);
            return NoContent();
        }
    }
}


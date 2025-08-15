using Microsoft.AspNetCore.Mvc;
using CMR_API.Models;
using CMR_API.Models.DTOs;
using CMR_API.Interfaces;
using System.Threading.Tasks;

namespace CMR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModuleController : ControllerBase
    {
        private readonly IModuleRepository _moduleRepository;
        public ModuleController(IModuleRepository moduleRepository)
        {
            _moduleRepository = moduleRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _moduleRepository.GetAllAsync());
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var module = await _moduleRepository.GetByIdAsync(id);
            if (module == null) return NotFound();
            return Ok(module);
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateModuleDto createDto)
        {
            var module = new Module
            {
                ModuleName = createDto.ModuleName
            };
            var created = await _moduleRepository.CreateAsync(module);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateModuleDto updateDto)
        {
            var module = new Module
            {
                Id = id,
                ModuleName = updateDto.ModuleName
            };
            await _moduleRepository.UpdateAsync(id, module);
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _moduleRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}

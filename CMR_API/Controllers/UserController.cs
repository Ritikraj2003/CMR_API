using Microsoft.AspNetCore.Mvc;
using CMR_API.Models;
using CMR_API.Models.DTOs;
using CMR_API.Interfaces;
using System.Threading.Tasks;
using System.Linq;

namespace CMR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok((await _userRepository.GetAllAsync()).AsQueryable());
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto createDto)
        {
            var user = new User
            {
                Name = createDto.Name,
                Email = createDto.Email,
                Password = createDto.Password,
                RoleId = createDto.RoleId
            };
            var created = await _userRepository.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UpdateUserDto updateDto)
        {
            var user = new User
            {
                Id = id,
                Name = updateDto.Name,
                Email = updateDto.Email,
                Password = updateDto.Password,
                RoleId = updateDto.RoleId
            };
            await _userRepository.UpdateAsync(id, user);
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _userRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}


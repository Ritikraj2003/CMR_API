using Microsoft.AspNetCore.Mvc;
using CMR_API.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using CMR_API.Models;

namespace CMR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IFeatureRepository _featureRepository;
        public LoginController(IUserRepository userRepository, IRoleRepository roleRepository, IFeatureRepository featureRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _featureRepository = featureRepository;
        }

        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var role = await _roleRepository.GetByIdAsync(user.RoleId);
            List<Feature> features = new List<Feature>();
            if (role != null && role.FeatureIds != null && role.FeatureIds.Any())
            {
                var allFeatures = await _featureRepository.GetAllAsync();
                features = allFeatures.Where(f => role.FeatureIds.Contains(f.Id)).ToList();
            }
            return Ok(new { user.Id, user.Name, user.Email, Role = role?.Name, Features = features });
        }
    }
}

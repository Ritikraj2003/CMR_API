using Microsoft.AspNetCore.Mvc;
using CMR_API.Interfaces;
using CMR_API.Models.DTOs;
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

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u => u.Email == loginDto.Email && u.Password == loginDto.Password);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var role = await _roleRepository.GetByIdAsync(user.RoleId);
            List<string> permissions = new List<string>();
            bool isSuperAdmin = false;
            
            if (role != null && role.FeatureIds != null && role.FeatureIds.Any())
            {
                var allFeatures = await _featureRepository.GetAllAsync();
                var features = allFeatures.Where(f => role.FeatureIds.Contains(f.Id)).ToList();
                permissions = features.Select(f => f.FeatureCode).ToList();
                
                // Check if user is Super Admin (has all permissions)
                var totalFeatures = await _featureRepository.GetAllAsync();
                isSuperAdmin = permissions.Count() == totalFeatures.Count();
            }

            var response = new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = role?.Name,
                Token = "dummy-token", // In production, generate JWT token here
                Permissions = permissions,
                IsSuperAdmin = isSuperAdmin
            };

            return Ok(response);
        }
    }
}

using System.Collections.Generic;

namespace CMR_API.Models.DTOs
{
    // Create DTOs (No ID required - MongoDB will auto-generate)
    public class CreateModuleDto
    {
        public string ModuleName { get; set; }
    }

    public class CreateFeatureDto
    {
        public string FeatureName { get; set; }
        public string FeatureCode { get; set; }
        public string ModuleId { get; set; }
    }

    public class CreateRoleDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> FeatureIds { get; set; }
    }

    public class CreateUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string RoleId { get; set; }
    }

    // Update DTOs (ID required for updates)
    public class UpdateModuleDto
    {
        public string Id { get; set; }
        public string ModuleName { get; set; }
    }

    public class UpdateFeatureDto
    {
        public string Id { get; set; }
        public string FeatureName { get; set; }
        public string FeatureCode { get; set; }
        public string ModuleId { get; set; }
    }

    public class UpdateRoleDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> FeatureIds { get; set; }
    }

    public class UpdateUserDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string RoleId { get; set; }
    }

    // Authentication DTOs
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponseDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string Token { get; set; }
        public List<string> Permissions { get; set; }
        public bool IsSuperAdmin { get; set; }
    }
}


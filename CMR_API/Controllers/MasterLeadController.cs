using CMR_API.Interfaces;
using CMR_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMR_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterLeadController : ControllerBase
    {
        private readonly IMasterLead masterLead;

        public MasterLeadController(IMasterLead masterLead)
        {
            this.masterLead = masterLead;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMasterLead()
        {
            var response = new ServiceResponse<IEnumerable<MasterLead>>();
            try
            {
                response.Data = await masterLead.GetAllAsync();
                response.Success = true;
                response.Message = "Leads retrieved successfully";
            }
            catch (Exception ex)
            {
                {
                    response.Success = false;
                    response.Message = $"Error: {ex.Message}";
                }

            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddMasterLead(List<MasterLead> leads)
        {
            var response = new ServiceResponse<IEnumerable<MasterLead>>();
            if (leads == null || leads.Count == 0)
            {
                response.Success = false;
                response.Message = "No leads provided";
                return BadRequest(response);
            }

            try
            {
                await masterLead.AddBulkAsync(leads);
                response.Data = null;
                response.Success = true;
                response.Message = "Data saved successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error: {ex.Message}";
            }
            return Ok(response);
        }
    }
}

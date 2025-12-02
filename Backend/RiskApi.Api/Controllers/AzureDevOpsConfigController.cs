using Microsoft.AspNetCore.Mvc;
using RiskApi.Application.DTO;
using RiskApi.Application.Interfaces;

namespace RiskApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AzureDevOpsConfigController : ControllerBase
    {
        private readonly IAzureDevOpsConfigService _service;

        public AzureDevOpsConfigController(IAzureDevOpsConfigService service)
        {
            _service = service;
        }

       
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AzureDevOpsConfigDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var created = await _service.CreateAsync(request);

                return Ok(created); 
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var results = await _service.GetAllAsync();
            return Ok(results);
        }

        [HttpGet("by-azuredevopsid/{azureDevOpsId}")]
        public async Task<IActionResult> GetByAzureDevOpsId(string azureDevOpsId)
        {
            var result = await _service.GetByAzureDevOpsIdAsync(azureDevOpsId);

            if (result == null)
                return NotFound(new { message = "Azure DevOps config not found." });

            return Ok(result); 
        }
    }
}

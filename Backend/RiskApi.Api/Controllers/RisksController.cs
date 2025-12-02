using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using RiskApi.Application.Interfaces;

namespace RiskApi.Controllers
{
    [ApiController]
    [Route("api/risk")]
    public class RisksController : ControllerBase
    {
        private readonly IRiskService _riskService;

        public RisksController(IRiskService riskService)
        {
            _riskService = riskService;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveRisk([FromBody] SaveRiskRequest request)
        {
            try
            {
                var json = JObject.FromObject(request.JsonData);
                var risk = await _riskService.SaveRiskAsync(request.DocumentName, json);

                return Ok(risk);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class SaveRiskRequest
    {
        public required string DocumentName { get; set; }
        public required object JsonData { get; set; }
    }
}

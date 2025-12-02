using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using RiskApi.Configurations;
using RiskApi.Application.Models;
using RiskApi.Application.Interfaces;
using RiskApi.Application.Services;
using Newtonsoft.Json;

namespace RiskApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentsController : ControllerBase
    {
        private readonly AzureDevOpsSettings _settings;
        private readonly IAzureDevOpsConfigService _configService;
        private readonly IHttpClientFactory _httpClientFactory;

        public IncidentsController(
            IHttpClientFactory httpClientFactory,
            IAzureDevOpsConfigService configService,
            IOptions<AzureDevOpsSettings> settings)
        {
            _httpClientFactory = httpClientFactory;
            _configService = configService;
            _settings = settings.Value;
        }

        [HttpPost("publish")]
        public async Task<IActionResult> PublishRisk([FromBody] RiskAnalysis req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.AzureDevOpsId))
                return BadRequest(new { message = "Invalid request payload." });

           
            var configFull = await _configService.GetFullByAzureDevOpsIdAsync(req.AzureDevOpsId);
            if (configFull == null)
                return BadRequest(new { message = $"Azure DevOps configuration not found for '{req.AzureDevOpsId}'." });

            if (string.IsNullOrWhiteSpace(configFull.Organization) ||
                string.IsNullOrWhiteSpace(configFull.Project) ||
                string.IsNullOrWhiteSpace(configFull.PatEncrypted))
            {
                return StatusCode(500, new
                {
                    message = "Azure DevOps settings are not configured (Organization, Project, PAT)."
                });
            }

            var pat = _configService.DecryptPat(configFull);

           
            var client = _httpClientFactory.CreateClient();
            var token = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var storyOps = new List<object>
            {
                new { op = "add", path = "/fields/System.Title", value = req.RiskName },
                new { op = "add", path = "/fields/System.Description", value = req.RiskName }
            };

            var storyUrl = $"https://dev.azure.com/{configFull.Organization}/{configFull.Project}/_apis/wit/workitems/$User%20Story?api-version=7.0";

            var storyContent = new StringContent(
                JsonConvert.SerializeObject(storyOps),
                Encoding.UTF8,
                "application/json-patch+json"
            );

            var storyResponse = await client.PostAsync(storyUrl, storyContent);
            var storyBody = await storyResponse.Content.ReadAsStringAsync();

            if (!storyResponse.IsSuccessStatusCode)
                return StatusCode((int)storyResponse.StatusCode, new { message = "Failed to create User Story", details = storyBody });

            var storyJson = JsonDocument.Parse(storyBody).RootElement;
            var storyId = storyJson.GetProperty("id").GetInt32();

            
            var createdTasks = new List<object>();

            foreach (var task in req.Tasks)
            {
                int priority = task.Severity?.ToLower() switch
                {
                    "high" => 1,
                    "medium" => 2,
                    "low" => 3,
                    _ => 3
                };

                var taskOps = new List<object>
                {
                    new { op = "add", path = "/fields/System.Title", value = task.Action },
                    new { op = "add", path = "/fields/System.Description", value = task.Action },
                    new { op = "add", path = "/fields/Microsoft.VSTS.Common.Priority", value = priority },
                    new { op = "add", path = "/fields/Custom.DueDate", value = task.Date },
                    new { op = "add", path = "/fields/System.AssignedTo", value = task.AssignedTo },
                    new { 
                        op = "add", 
                        path = "/relations/-", 
                        value = new
                        {
                            rel = "System.LinkTypes.Hierarchy-Reverse",
                            url = $"https://dev.azure.com/{configFull.Organization}/{configFull.Project}/_apis/wit/workItems/{storyId}",
                            attributes = new { comment = "Child task of the User Story" }
                        }
                    }
                };

                var taskUrl = $"https://dev.azure.com/{configFull.Organization}/{configFull.Project}/_apis/wit/workitems/$Task?api-version=7.0";
                var taskContent = new StringContent(
                    JsonConvert.SerializeObject(taskOps),
                    Encoding.UTF8,
                    "application/json-patch+json"
                );

                var taskResponse = await client.PostAsync(taskUrl, taskContent);
                var taskBody = await taskResponse.Content.ReadAsStringAsync();

                if (taskResponse.IsSuccessStatusCode)
                {
                    var json = JsonDocument.Parse(taskBody).RootElement;
                    createdTasks.Add(new
                    {
                        id = json.GetProperty("id").GetInt32(),
                        title = task.Action
                    });
                }
                else
                {
                    createdTasks.Add(new
                    {
                        title = task.Action,
                        error = taskBody
                    });
                }
            }

            
            return Ok(new
            {
                message = "User Story and Tasks created successfully",
                userStoryId = storyId,
                azureDevOpsId = req.AzureDevOpsId,
                tasks = createdTasks
            });
        }
    }
}

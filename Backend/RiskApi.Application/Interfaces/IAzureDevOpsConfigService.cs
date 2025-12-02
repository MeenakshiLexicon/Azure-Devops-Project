using RiskApi.Application.DTO;
using RiskApi.Application.Models;

namespace RiskApi.Application.Interfaces
{
    public interface IAzureDevOpsConfigService
    {
        Task<AzureDevOpsConfigResponseDto> CreateAsync(AzureDevOpsConfigDto dto);
        Task<IEnumerable<AzureDevOpsConfigResponseDto>> GetAllAsync();
        Task<AzureDevOpsConfigResponseDto?> GetByAzureDevOpsIdAsync(string azureDevOpsId);
        string DecryptPat(AzureDevOpsConfig config);
        Task<AzureDevOpsConfig?> GetFullByAzureDevOpsIdAsync(string azureDevOpsId);
    }
}

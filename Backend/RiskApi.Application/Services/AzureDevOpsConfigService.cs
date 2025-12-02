using Microsoft.Azure.Cosmos;
using RiskApi.Application.DTO;
using RiskApi.Application.Interfaces;
using RiskApi.Application.Models;

namespace RiskApi.Application.Services
{
    public class AzureDevOpsConfigService : IAzureDevOpsConfigService
    {
        private readonly Container _container;

        public AzureDevOpsConfigService(CosmosClient client, string databaseName, string containerName)
        {
            _container = client.GetContainer(databaseName, containerName);
        }

        // Check if AzureDevOpsId already exists
        private async Task<bool> ExistsAsync(string azureDevOpsId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.AzureDevOpsId = @id")
                .WithParameter("@id", azureDevOpsId);

            var iterator = _container.GetItemQueryIterator<AzureDevOpsConfig>(query);

            while (iterator.HasMoreResults)
            {
                var results = await iterator.ReadNextAsync();
                if (results.Any())
                    return true;
            }

            return false;
        }

        // Create new config
        public async Task<AzureDevOpsConfigResponseDto> CreateAsync(AzureDevOpsConfigDto dto)
        {
            if (await ExistsAsync(dto.AzureDevOpsId))
                throw new InvalidOperationException($"AzureDevOpsId '{dto.AzureDevOpsId}' already exists.");

            var model = new AzureDevOpsConfig
            {
                Id = Guid.NewGuid().ToString(),
                AzureDevOpsId = dto.AzureDevOpsId,
                Organization = dto.Organization,
                Project = dto.Project,
                PatEncrypted = EncryptionHelper.EncryptString(dto.Pat)
            };

            await _container.CreateItemAsync(model, new PartitionKey(model.Id));

            return new AzureDevOpsConfigResponseDto
            {
                AzureDevOpsId = model.AzureDevOpsId,
                Organization = model.Organization,
                Project = model.Project,
                PatEncrypted = "***stored securely***"
            };
        }

        // Get all configs (DTO with PAT hidden)
        public async Task<IEnumerable<AzureDevOpsConfigResponseDto>> GetAllAsync()
        {
            var iterator = _container.GetItemQueryIterator<AzureDevOpsConfig>();
            var list = new List<AzureDevOpsConfig>();

            while (iterator.HasMoreResults)
            {
                list.AddRange(await iterator.ReadNextAsync());
            }

            return list.Select(x => new AzureDevOpsConfigResponseDto
            {
                AzureDevOpsId = x.AzureDevOpsId,
                Organization = x.Organization,
                Project = x.Project,
                PatEncrypted = "***stored securely***"
            });
        }

        // Get config by AzureDevOpsId (DTO with PAT hidden)
        public async Task<AzureDevOpsConfigResponseDto?> GetByAzureDevOpsIdAsync(string azureDevOpsId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.AzureDevOpsId = @id")
                .WithParameter("@id", azureDevOpsId);

            var iterator = _container.GetItemQueryIterator<AzureDevOpsConfig>(query);

            while (iterator.HasMoreResults)
            {
                var results = await iterator.ReadNextAsync();
                var config = results.FirstOrDefault();
                if (config != null)
                {
                    return new AzureDevOpsConfigResponseDto
                    {
                        AzureDevOpsId = config.AzureDevOpsId,
                        Organization = config.Organization,
                        Project = config.Project,
                        PatEncrypted = "***stored securely***"
                    };
                }
            }

            return null;
        }

        // Get full config for internal use (including PAT)
        public async Task<AzureDevOpsConfig?> GetFullByAzureDevOpsIdAsync(string azureDevOpsId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.AzureDevOpsId = @id")
                .WithParameter("@id", azureDevOpsId);

            var iterator = _container.GetItemQueryIterator<AzureDevOpsConfig>(query);

            while (iterator.HasMoreResults)
            {
                var results = await iterator.ReadNextAsync();
                var config = results.FirstOrDefault();
                if (config != null) return config;
            }

            return null;
        }

        // Decrypt PAT
        public string DecryptPat(AzureDevOpsConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (string.IsNullOrWhiteSpace(config.PatEncrypted))
                throw new InvalidOperationException("PAT is missing.");

            return EncryptionHelper.DecryptString(config.PatEncrypted);
        }
    }
}

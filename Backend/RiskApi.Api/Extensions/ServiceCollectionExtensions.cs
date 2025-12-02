using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Options;
using Microsoft.Azure.Cosmos;
using RiskApi.Configurations;
using RiskApi.Application.Services;
using RiskApi.Application.Interfaces;
using RiskApi.Infrastructure.Storage;

namespace RiskApi.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
        {
           
            services.Configure<CosmosDbSettings>(configuration.GetSection("CosmosDbSettings"));
            services.Configure<AzureDevOpsSettings>(configuration.GetSection("AzureDevOps"));

            services.AddSingleton(s =>
            {
                var cosmosOptions = s.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
                return new CosmosClient(cosmosOptions.ConnectionString);
            });

            
            services.AddSingleton<IRiskService>(s =>
            {
                var cosmosOptions = s.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
                return new CosmosDbService(
                    s.GetRequiredService<CosmosClient>(),
                    cosmosOptions.DatabaseName,
                    cosmosOptions.Containers.RiskContainer 
                );
            });

            services.AddSingleton<IAzureDevOpsConfigService>(s =>
            {
                var cosmosOptions = s.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
                return new AzureDevOpsConfigService(
                    s.GetRequiredService<CosmosClient>(),
                    cosmosOptions.DatabaseName,
                    cosmosOptions.Containers.AzureDevOpsContainer
                );
            });

            
            services.AddHttpClient();

            return services;
        }

        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Risk Assessment API",
                    Version = "v1",
                    Description = "API for managing Risk and Incidents data with Azure Cosmos DB"
                });
            });

            return services;
        }
    }
}

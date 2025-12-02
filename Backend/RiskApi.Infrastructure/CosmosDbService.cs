using Microsoft.Azure.Cosmos;
using Newtonsoft.Json.Linq;
using RiskApi.Application.Interfaces;
using RiskApi.Application.Models;

namespace RiskApi.Infrastructure.Storage
{
    public class CosmosDbService :IRiskService
    {
        private readonly Container _container;

        public CosmosDbService(CosmosClient client, string databaseName, string containerName)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            if (string.IsNullOrWhiteSpace(databaseName)) throw new ArgumentException("Database name cannot be null or empty.", nameof(databaseName));
            if (string.IsNullOrWhiteSpace(containerName)) throw new ArgumentException("Container name cannot be null or empty.", nameof(containerName));

            _container = client.GetContainer(databaseName, containerName);
        }

        public Dictionary<string, object?> ExtractHeaders(JObject json)
        {
            var headers = new Dictionary<string, object?>();

            foreach (var prop in json.Properties())
            {
                if (prop.Value.Type == JTokenType.Object)
                {
                    headers[prop.Name] = ExtractHeaders((JObject)prop.Value);
                }
                else if (prop.Value.Type == JTokenType.Array)
                {
                    var arrayItems = new List<object?>();
                    foreach (var item in prop.Value)
                    {
                        if (item.Type == JTokenType.Object)
                        {
                            arrayItems.Add(ExtractHeaders((JObject)item));
                        }
                        else
                        {
                            arrayItems.Add(null);
                        }
                    }
                    headers[prop.Name] = arrayItems;
                }
                else
                {
                    headers[prop.Name] = "";
                }
            }

            return headers;
        }

        public async Task<Risk> SaveRiskAsync(string documentName, object jsonData)
{
    if (jsonData == null) throw new ArgumentNullException(nameof(jsonData));

    JObject json = jsonData as JObject ?? JObject.FromObject(jsonData);

    var risk = new Risk
    {
        Id = documentName,
        DocumentName = documentName,
        Fields = ExtractHeaders(json)
    };

    try
    {
        await _container.ReadItemAsync<Risk>(documentName, new PartitionKey(documentName));
        throw new InvalidOperationException($"A document with the name '{documentName}' already exists.");
    }
    catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        await _container.CreateItemAsync(risk, new PartitionKey(documentName));
    }

    return risk;
}

    }
}

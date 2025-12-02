using Newtonsoft.Json.Linq;
using RiskApi.Application.Models;
using System.Threading.Tasks;

namespace RiskApi.Application.Interfaces
{
    public interface IRiskService
    {
        Task<Risk> SaveRiskAsync(string documentName, object jsonData);
    }
}

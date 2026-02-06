using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IModuleEndpointService
    {
        Task<GetCertificateModel> GetCertificate(int moduleEndpointId);
        Task DeleteModuleEndpointAsync(int moduleEndpointId);
        Task UploadCertificateAsync(int moduleEndpointId, byte[] certificate, string contentType);
        Task UpdateModuleEndpointAsync(int moduleId, ModuleEndpointUpdateModel moduleEndpointUpdateModels);
    }
}
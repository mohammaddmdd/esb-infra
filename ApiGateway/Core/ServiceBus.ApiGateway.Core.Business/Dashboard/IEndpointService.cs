using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IEndpointService
    {
        Task<List<RequestEndPoint>> GetEndpointListAsync();
        Task<RequestEndPoint> GetEndpointWithDetailsAsync(Guid endpointId);
        Task AddEndpointAsync(RequestEndPoint endpoint, bool importedFromFile);
        Task<List<RequestEndPoint>> StageCreationOfEndpointsAsync(List<RequestEndPoint> endpoint, bool importedFromFile = false);
        Task DeleteEndpointAsync(Guid endpointId);
        Task<GetCertificateModel> GetCertificate(Guid endpointId);
        Task UploadCertificateAsync(Guid endpointId, byte[] certificate);

        Task<RequestEndPoint> UpdateEndpointAsync(string name, Guid id, string address, CommunicationType communicationType,
            bool includeCertificate, string thumbPrint, string certificatePassword , string QueueUsername , string QueuePassword);
        Task DeleteCertificateAsync(Guid endpointId);
    }
}
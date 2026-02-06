using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IClientInfoServiceMappingExceptionFactory
    {
        InvalidDeleteEntityException InvalidClientInfoServiceMappingDelete(int clientInfoServiceMappingId);
        EntityNotFoundException ClientInfoServiceMappingNotFound(int clientInfoServiceMappingId);
        EntityException DuplicateForInput(ClientInfoServiceMapping clientInfoServiceMapping);

    }
}
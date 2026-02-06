using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IClientInfoAccessExceptionFactory
    {
        InvalidDeleteEntityException InvalidClientInfoAccessDelete(int clientInfoAccessId);
        EntityNotFoundException ClientInfoAccessNotFound(int clientInfoAccessId);
        EntityException DuplicateForInput(ClientInfoAccess clientInfoAccess);

    }
}
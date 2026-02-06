using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IClientBusinessRuleAccessExceptionFactory
    {

        EntityException DuplicateForInput(ClientBusinessRuleAccess clientBusinessRuleAccess);
        InvalidDeleteEntityException InvalidClientBusinessRuleAccessDelete(Guid id, Exception ex);
        Exception InsertClientBusinessRuleAccessError(string key, Guid id, string innerException);
        EntityNotFoundException ClientBusinessRuleAccessNotFound(Guid clientBusinessRuleAccessId);
        EntityNotFoundException ClientNotFound(int clientId);

    }
}
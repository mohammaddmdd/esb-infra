using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiStepClientExceptionFactory
    {
        EntityException DuplicateModuleApiStepClient(Guid moduleApiStepId, int clientId);
        Exception InsertModuleApiStepClientError(Guid moduleApiStepId, int clientId, string innerException);
        EntityNotFoundException ModuleApiStepClientNotFound(Guid moduleApiStepId, int clientId);
        InvalidDeleteEntityException InvalidModuleApiStepClientDelete(Guid moduleApiStepId, int clientId, Exception ex);

    }
}

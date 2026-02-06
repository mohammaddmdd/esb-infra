using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class ModuleApiStepClientExceptionFactory : IModuleApiStepClientExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleApiStepClientExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateModuleApiStepClient(Guid moduleApiStepId, int clientId)
        {
            return new EntityException("Duplicate ModuleApiStepClient", _stringLocalizer["DuplicateValue", moduleApiStepId + "_" + clientId], typeof(ModuleApiStepClient));

        }

        public Exception InsertModuleApiStepClientError(Guid moduleApiStepId, int clientId, string innerException)
        {
            throw new EntityException("Insert ModuleApiStepClient Error", _stringLocalizer["InsertError", "دسترسی کلاینت ", clientId.ToString()], typeof(ModuleApiStepClient), moduleApiStepId.ToString(), innerException);
        }

        public EntityNotFoundException ModuleApiStepClientNotFound(Guid moduleApiStepId, int clientId)
        {
            return new EntityNotFoundException(typeof(ModuleApiStepClient), moduleApiStepId.ToString() + "_" + clientId.ToString());
        }

        public InvalidDeleteEntityException InvalidModuleApiStepClientDelete(Guid moduleApiStepId, int clientId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(ModuleApiStepClient), moduleApiStepId.ToString()+ "_" + clientId.ToString());

        }

    }
}
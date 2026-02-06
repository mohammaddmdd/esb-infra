using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class ApiInputOutputTypeExceptionFactory : IModuleApiInputOutputTypeExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ApiInputOutputTypeExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateInputOutputType(string bankName, string apInputTypeId)
        {
            return new EntityException("Duplicate Api InputType", _stringLocalizer["DuplicateValue", bankName], typeof(ModuleApiInputOutputType), apInputTypeId);
        }

        public Exception InvalidApiInputOutputTypeDelete(int apiId, Guid id)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete"], typeof(ModuleApiInputOutputType), id.ToString());
        }

        public Exception ApiInputOutputTypeNotFound(Guid id)
        {
            return new EntityNotFoundException(typeof(ModuleApiInputOutputType), id.ToString());
        }
    }
}
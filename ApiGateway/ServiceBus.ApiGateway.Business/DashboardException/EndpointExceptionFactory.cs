using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class EndpointExceptionFactory : IEndpointExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public EndpointExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateEndpoint(string name)
        {
            return new EntityException("Duplicate endpoint", _stringLocalizer["DuplicateValue", name], typeof(RequestEndPoint));

        }

        public InvalidDeleteEntityException InvalidEndpointDelete(string name, Guid endpointd)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", name], typeof(RequestEndPoint), endpointd.ToString());

        }

        public EntityNotFoundException EndpointNotFound(Guid endpointId)
        {
            return new EntityNotFoundException(typeof(RequestEndPoint), endpointId.ToString());
        }

        public Exception InsertEndpointError(string name,Guid id,string innerException)
        {
            throw new EntityException("Insert Or Update Endpoint Error", _stringLocalizer["InsertOrUpdateError","سرویس‌دهنده" ,name], typeof(RequestEndPoint),id.ToString(), innerException);
        }

        public EntityException CertificateFileIsNotValid()
        {
            throw new EntityException("Certificate file is not valid", _stringLocalizer["FileIsNotValid"], typeof(ModuleEndPoint));
        }
    }
}
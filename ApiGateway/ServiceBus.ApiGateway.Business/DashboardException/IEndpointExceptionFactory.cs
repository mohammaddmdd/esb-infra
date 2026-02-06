using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IEndpointExceptionFactory
    {
        EntityNotFoundException EndpointNotFound(Guid endpointId);
        InvalidDeleteEntityException InvalidEndpointDelete(string name, Guid endpointId);
        EntityException DuplicateEndpoint(string name);
        Exception InsertEndpointError(string name, Guid id, string innerException);
        EntityException CertificateFileIsNotValid();
    }
}

using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleEndpointExceptionFactory
    {
        InvalidDeleteEntityException InvalidModuleEndpointDelete(int moduleEndpointId);
        EntityNotFoundException ModuleEndpointNotFound(int moduleEndpointId);
        EntityException InvalidUrl();
        EntityException DuplicateModuleEndpointUrl(string url);
        EntityException ModuleEndPointNotBelongToModule();
        EntityException CertificateFileIsNotValid();
    }
}

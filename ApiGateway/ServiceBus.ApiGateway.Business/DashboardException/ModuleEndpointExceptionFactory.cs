using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ModuleEndpointExceptionFactory : IModuleEndpointExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleEndpointExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateModuleEndpointUrl(string url)
        {
            return new EntityException("DuplicateModuleEndpointUrl", _stringLocalizer["DuplicateModuleEndpointUrl", url], typeof(ModuleEndPoint));
        }

        public InvalidDeleteEntityException InvalidModuleEndpointDelete(int moduleEndpointId)
        {
            return new InvalidDeleteEntityException(typeof(ModuleEndPoint), moduleEndpointId.ToString());
        }

        public EntityException InvalidUrl()
        {
            return new EntityException("Url Is Not Valid", _stringLocalizer["UrlIsNotValid"], typeof(ModuleEndPoint));
        }

        public EntityException ModuleEndPointNotBelongToModule()
        {
            return new EntityException("ModuleEndPoint is not belog to Module", _stringLocalizer["ModuleEndPointNotBelongToModule"], typeof(ModuleEndPoint));
        }

        public EntityNotFoundException ModuleEndpointNotFound(int moduleEndpointId)
        {
            return new EntityNotFoundException(typeof(ModuleEndPoint), moduleEndpointId.ToString());
        }

        public EntityException CertificateFileIsNotValid()
        {
            throw new EntityException("Certificate file is not valid", _stringLocalizer["FileIsNotValid"], typeof(ModuleEndPoint));
        }
    }
}

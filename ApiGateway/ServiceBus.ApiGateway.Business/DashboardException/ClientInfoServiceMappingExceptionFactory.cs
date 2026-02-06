using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ClientInfoServiceMappingExceptionFactory : IClientInfoServiceMappingExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ClientInfoServiceMappingExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidClientInfoServiceMappingDelete(int clientInfoServiceMappingId)
        {
            return new InvalidDeleteEntityException(typeof(ClientInfoServiceMapping), clientInfoServiceMappingId.ToString());
        }

        public EntityNotFoundException ClientInfoServiceMappingNotFound(int clientInfoServiceMappingId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientInfoServiceMappingNotFound", clientInfoServiceMappingId.ToString()], typeof(ClientInfoServiceMapping), clientInfoServiceMappingId.ToString());
        }

        public EntityException DuplicateForInput(ClientInfoServiceMapping clientInfoServiceMapping)
        {
            return new EntityException($"Duplicate ClientInfoServiceMapping {clientInfoServiceMapping.Id}", _stringLocalizer["DuplicateValue", $"(EsbApiId = {clientInfoServiceMapping.EsbApiId} , ClientInfoServiceId = {clientInfoServiceMapping.ClientInfoServiceId})"], typeof(ClientInfoServiceMapping));
        }

    }
}
using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ClientInfoAccessExceptionFactory : IClientInfoAccessExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ClientInfoAccessExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidClientInfoAccessDelete(int clientInfoAccessId)
        {
            return new InvalidDeleteEntityException(typeof(Customer), clientInfoAccessId.ToString());
        }

        public EntityNotFoundException ClientInfoAccessNotFound(int clientInfoAccessId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientInfoAccessNotFound", clientInfoAccessId.ToString()], typeof(ClientInfoAccess), clientInfoAccessId.ToString());
        }
        public EntityException DuplicateForInput(ClientInfoAccess clientInfoAccess)
        {
            return new EntityException($"Duplicate ClientInfoAccess {clientInfoAccess.Id}", _stringLocalizer["DuplicateValue", $"(UserName = {clientInfoAccess.UserName}, GateType = {clientInfoAccess.GateType}, Ip = {clientInfoAccess.Ip})"], typeof(ClientInfoAccess));
        }

    }
}
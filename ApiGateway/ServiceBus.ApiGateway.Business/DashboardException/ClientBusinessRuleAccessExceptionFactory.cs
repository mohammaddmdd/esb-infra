using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ClientBusinessRuleAccessExceptionFactory : IClientBusinessRuleAccessExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ClientBusinessRuleAccessExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidClientBusinessRuleAccessDelete(Guid id, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(ClientBusinessRuleAccess), id.ToString());
        }

        public Exception InsertClientBusinessRuleAccessError(string key, Guid id, string innerException)
        {
            throw new EntityException("Insert ClientBusinessRuleAccess Error", _stringLocalizer["InsertError", "ClientBusinessRuleAccess ", key], typeof(ClientBusinessRuleAccess), id.ToString(), innerException);
        }

        public EntityException DuplicateForInput(ClientBusinessRuleAccess clientBusinessRuleAccess)
        {
            return new EntityException($"Duplicate ClientBusinessRuleAccess {clientBusinessRuleAccess.Id}", _stringLocalizer["DuplicateValue", $"(Id = {clientBusinessRuleAccess.Id})"], typeof(ClientBusinessRuleAccess));
        }

        public EntityNotFoundException ClientBusinessRuleAccessNotFound(Guid clientBusinessRuleAccessId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientBusinessRuleAccessNotFound", clientBusinessRuleAccessId.ToString()], typeof(ClientBusinessRuleAccess), clientBusinessRuleAccessId.ToString());
        }

        public EntityNotFoundException ClientNotFound(int clientId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientNotFound", clientId.ToString()], typeof(Client), clientId.ToString());
        }

    }
}
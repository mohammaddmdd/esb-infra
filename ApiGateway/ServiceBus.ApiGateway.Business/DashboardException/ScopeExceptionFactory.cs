using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ScopeExceptionFactory : IScopeExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ScopeExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidScopeDelete(int scopeId)
        {
            return new InvalidDeleteEntityException(typeof(Customer), scopeId.ToString());
        }

        public EntityNotFoundException ScopeNotFound(int scopeId)
        {
            return new EntityNotFoundException(_stringLocalizer["ScopeNotFound", scopeId.ToString()], typeof(Scope), scopeId.ToString());
        }

        public InvalidDeleteEntityException InvalidScopeDelete(string scopeName, int scopeId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteScope", scopeName], typeof(Scope), scopeId.ToString());
        }

        public EntityNotFoundException ModuleApiNotFound(int moduleApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiNotFound", moduleApiId.ToString()], typeof(ModuleApi), moduleApiId.ToString());
        }

        public EntityException DuplicateForInput(Scope scope)
        {
            return new EntityException($"Duplicate Scope {scope.Id}", _stringLocalizer["DuplicateValue", $"(Name = {scope?.Name})"], typeof(Scope));
        }

        public EntityException OAuthServerError(Scope scope)
        {
            return new EntityException($"OAuth Server Error ", _stringLocalizer["OAuth Server Error", $"(Name = {scope?.Name})"], typeof(Scope));
        }


        public EntityException DuplicateForInput(ScopeModuleApi scopeModuleApi)
        {
            return new EntityException($"Duplicate ScopeModuleApi {scopeModuleApi.Id}", _stringLocalizer["DuplicateValue", $"(Id = {scopeModuleApi.Id})"], typeof(ScopeModuleApi));
        }

        public EntityNotFoundException ScopeModuleApiNotFound(int scopeModuleApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["ScopeModuleApiNotFound", scopeModuleApiId.ToString()], typeof(ScopeModuleApi), scopeModuleApiId.ToString());
        }

    }
}
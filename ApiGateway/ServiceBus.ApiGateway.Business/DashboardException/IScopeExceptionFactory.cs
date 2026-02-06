using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IScopeExceptionFactory
    {
        InvalidDeleteEntityException InvalidScopeDelete(int scopeId);
        EntityNotFoundException ScopeNotFound(int scopeId);
        EntityException DuplicateForInput(Scope scope);
        EntityException OAuthServerError(Scope scope);
        EntityException DuplicateForInput(ScopeModuleApi scopeModuleApi);
        EntityNotFoundException ScopeModuleApiNotFound(int scopeModuleApiId);
        EntityNotFoundException ModuleApiNotFound(int moduleApiId);
        InvalidDeleteEntityException InvalidScopeDelete(string scopeName, int scopeId);


    }
}
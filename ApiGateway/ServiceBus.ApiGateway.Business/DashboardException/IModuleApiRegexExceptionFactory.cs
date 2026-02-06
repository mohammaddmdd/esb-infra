using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiRegexExceptionFactory
    {
        EntityException DuplicateRegexForInput(string inputRegex);
        Exception InvalidApiRegexDelete(Guid id, string name);
        Exception ApiRegexNotFound(Guid id);
    }
}
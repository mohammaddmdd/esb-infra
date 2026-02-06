using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiInputOutputTypeExceptionFactory
    {
        EntityException DuplicateInputOutputType(string bankName, string inputType);
        Exception InvalidApiInputOutputTypeDelete(int apiId, Guid id);
        Exception ApiInputOutputTypeNotFound(Guid id);
    }
}
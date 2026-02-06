using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IMediatorRegexExceptionFactory
    {
        EntityException DuplicateRegexForInput(string inputRegex);
        Exception InvalidMediatorRegexDelete(Guid id, string name);
        Exception MediatorRegexNotFound(Guid id);
        Exception InsertOrUpdateMediatorRegexError(string regexInput, Guid id);
    }
}
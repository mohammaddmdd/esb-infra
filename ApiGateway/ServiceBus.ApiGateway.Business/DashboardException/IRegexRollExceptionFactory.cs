using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IRegexRollExceptionFactory
    {
        EntityNotFoundException RegexRollNotFound(Guid regexRollId);
        InvalidDeleteEntityException InvalidRegexRollDelete(string name, Guid regexRolld);
        EntityException DuplicateRegexRoll(string name);
        Exception InsertOrUpdateRegexRollError(string name,Guid id);
    }
}

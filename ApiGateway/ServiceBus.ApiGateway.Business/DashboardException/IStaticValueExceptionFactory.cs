using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IStaticValueExceptionFactory
    {
        EntityNotFoundException StaticValueNotFound(Guid StaticValueId);
        EntityNotFoundException StaticValueNotFound(string name, int id);
        InvalidDeleteEntityException InvalidStaticValueDelete(Guid StaticValueId, Exception ex);
        EntityException DuplicateStaticValue(string name);
        EntityException InvalidStaticValue(string name);
        Exception InsertStaticValueError(string name, Guid id, string innerException);

    }
}

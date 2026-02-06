using ServiceBus.Exceptions;
using System;
using EntityException = ServiceBus.Exceptions.EntityException;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IBusinessRuleExceptionFactory
    {
        EntityException DuplicateEntity(Type entityType, string title);
        Exception InvalidFile();
        Exception FieldUpdatingImpossible(string fieldName);
    }
}

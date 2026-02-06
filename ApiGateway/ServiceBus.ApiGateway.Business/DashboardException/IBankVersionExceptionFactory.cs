using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IBankVersionExceptionFactory
    {
        EntityNotFoundException BankVersionNotFound(Guid bankVersionId);
        InvalidDeleteEntityException InvalidBankVersionDelete(string bankName, Guid bankVersionId);
        EntityException DuplicateBankVersion(string name,string version);
    }
}

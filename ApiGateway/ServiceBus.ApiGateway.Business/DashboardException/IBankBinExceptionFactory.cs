using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IBankBinExceptionFactory
    {
        EntityNotFoundException BankBinNotFound(Guid bankBinId);
        InvalidDeleteEntityException InvalidBankBinDelete(string bankBinEnName, Guid bankBinId);
        EntityException DuplicateBankBin(int bin);
    }
}

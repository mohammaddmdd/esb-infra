using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class BankBinExceptionFactory : IBankBinExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public BankBinExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityNotFoundException BankBinNotFound(Guid bankBinId)
        {
            return new EntityNotFoundException(_stringLocalizer["BankBinNotFound", bankBinId.ToString()], typeof(BankBin), bankBinId.ToString());
        }
        public InvalidDeleteEntityException InvalidBankBinDelete(string bankBinEnName, Guid bankBinId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteBankBin", bankBinEnName], typeof(BankBin), bankBinId.ToString());
        }
        public EntityException DuplicateBankBin(int bin)
        {
            return new EntityException("Duplicate BankBin", _stringLocalizer["DuplicateValue", bin.ToString()], typeof(BankBin));
        }
    }
}

using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class BankVersionExceptionFactory : IBankVersionExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public BankVersionExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityNotFoundException BankVersionNotFound(Guid bankVersionId)
        {
            return new EntityNotFoundException(_stringLocalizer["BankVersionNotFound", bankVersionId.ToString()], typeof(BankVersion), bankVersionId.ToString());
        }
        public InvalidDeleteEntityException InvalidBankVersionDelete(string bankVersionName, Guid bankVersionId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteBankVersion", bankVersionName], typeof(BankVersion), bankVersionId.ToString());
        }
        public EntityException DuplicateBankVersion(string name, string version)
        {
            return new EntityException("Duplicate BankVersion", _stringLocalizer["DuplicateValue", $"{name}-{version}"], typeof(BankVersion));
        }
    }
}

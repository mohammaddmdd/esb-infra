using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class BusinessRuleExceptionFactory : IBusinessRuleExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public BusinessRuleExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateEntity(Type entityType, string title)
        {
            return new EntityException(@"Duplicate {entityType.ToString()}", _stringLocalizer["DuplicateValue", title], entityType);
        }

        public Exception InvalidFile()
        {
            throw new EntityException("Wrong File", _stringLocalizer["FileIsInvalid"], typeof(BusinessRuleTemplate));
        }

        public Exception FieldUpdatingImpossible(string fieldName)
        {
            throw new EntityException("Impossible Operation", _stringLocalizer["FieldUpdatingImpossible", fieldName], typeof(BusinessRuleTemplate));
        }
    }
}
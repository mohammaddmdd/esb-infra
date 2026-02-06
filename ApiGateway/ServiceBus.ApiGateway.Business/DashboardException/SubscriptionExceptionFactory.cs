using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class SubscriptionExceptionFactory : ISubscriptionExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public SubscriptionExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateIpLimitation(string fromIpAddress, string toIpAddress)
        {
            return new EntityException("Duplicate SubscriptionIpLimitation", _stringLocalizer["DuplicateIpLimitation", fromIpAddress, toIpAddress], typeof(SubscriptionEndpoint));
        }

        public EntityException DuplicatePeriodType(RulePeriodType periodType)
        {
            return new EntityException("Duplicate PeriodType", _stringLocalizer["DuplicatePeriodType", _stringLocalizer[(periodType).ToString()]], typeof(SubscriptionApiRule));
        }

        public EntityException DuplicatePriceDate(DateTime fromDate)
        {
            return new EntityException($"Duplicate FromDate:{fromDate}", _stringLocalizer["DuplicateValue", _stringLocalizer["Date"]], typeof(SubscriptionApiPrice));
        }

        public EntityException DuplicateSubscription()
        {
            return new EntityException("Duplicate Subscription", _stringLocalizer["DuplicateSubscription"], typeof(Subscription));
        }

        public InvalidDeleteEntityException InvalidSubscriptionDelete(int subscriptionId)
        {
            return new InvalidDeleteEntityException(typeof(Subscription), subscriptionId.ToString());
        }

        public EntityException RecordNotBelongToSubscriptionApi(int wrongId, int subscriptionApiId, Type type)
        {
            return new EntityException("Record is not belog to SubscriptionApi", _stringLocalizer["SubscriptionApiRecordDetailIsNotValid", wrongId, subscriptionApiId], typeof(SoapModuleApiReplaceItem));
        }

        public EntityException SubscriptionApiExists()
        {
            return new EntityException("Subscription Api already exists", _stringLocalizer["SubscriptionApiAlreadyExists"], typeof(SubscriptionApi));
        }

        public EntityNotFoundException SubscriptionApiNotFound(int subscriptionApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["SubscriptionApiNotFound", subscriptionApiId], typeof(SubscriptionApi), subscriptionApiId.ToString());
        }

        public EntityNotFoundException SubscriptionApiPriceNotFound(int subApiPriceId)
        {
            return new EntityNotFoundException(typeof(SubscriptionApiPrice), subApiPriceId.ToString());
        }

        public EntityException SubscriptionEndpointExists()
        {
            return new EntityException("Subscription Endpoint already exists", _stringLocalizer["SubscriptionEndpointAlreadyExists"], typeof(SubscriptionEndpoint));
        }

        public EntityNotFoundException SubscriptionEndpointNotFound(int subscriptionEndpointId)
        {
            return new EntityNotFoundException(_stringLocalizer["SubscriptionEndpointNotFound", subscriptionEndpointId.ToString()], typeof(SubscriptionApi), subscriptionEndpointId.ToString());
        }

        public EntityNotFoundException SubscriptionIpLimitationNotFound(int subscriptionIpLimitationId)
        {
            return new EntityNotFoundException(_stringLocalizer["IpLimitationNotFound", subscriptionIpLimitationId.ToString()], typeof(SubscriptionIpLimitation), subscriptionIpLimitationId.ToString());
        }

        public EntityNotFoundException SubscriptionNotFound(int subscriptionId)
        {
            return new EntityNotFoundException(typeof(Subscription), subscriptionId.ToString());
        }

        public EntityException UnableToChangeSubApiPrice(int subscriptionApiId, DateTime fromDate)
        {
            return new EntityException($"There is Active Invoice for SubscriptionApiId:{subscriptionApiId} and FromDate:{fromDate}", _stringLocalizer["UnableToChangeSubApiPrice"], typeof(SubscriptionApiPrice), subscriptionApiId.ToString());
        }

        public EntityException UnableToEncryptGetRequest(int subscriptionApiId)
        {
            return new EntityException($"Can not encrypt request with MethodType:Get for SubscriptionApiId:{subscriptionApiId}", _stringLocalizer["UnableToEncryptGetRequest"], typeof(SubscriptionApi), subscriptionApiId.ToString());
        }
    }
}
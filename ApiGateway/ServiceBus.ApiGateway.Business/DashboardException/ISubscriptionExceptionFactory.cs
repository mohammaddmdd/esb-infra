using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface ISubscriptionExceptionFactory
    {
        EntityNotFoundException SubscriptionNotFound(int subscriptionId);
        InvalidDeleteEntityException InvalidSubscriptionDelete(int subscriptionId);
        EntityException DuplicateSubscription();
        EntityException SubscriptionApiExists();
        EntityException SubscriptionEndpointExists();
        EntityNotFoundException SubscriptionEndpointNotFound(int subscriptionEndpointId);
        EntityException DuplicateIpLimitation(string fromIpAddress, string toIpAddress);
        EntityNotFoundException SubscriptionIpLimitationNotFound(int subscriptionIpLimitationId);
        EntityNotFoundException SubscriptionApiNotFound(int subscriptionApiId);
        EntityException DuplicatePeriodType(RulePeriodType periodType);
        EntityException RecordNotBelongToSubscriptionApi(int wrongId, int subscriptionApiId, Type type);
        EntityException UnableToChangeSubApiPrice(int subscriptionApiId, DateTime fromDate);
        EntityException DuplicatePriceDate(DateTime fromDate);
        EntityNotFoundException SubscriptionApiPriceNotFound(int subApiPriceId);
        EntityException UnableToEncryptGetRequest(int subscriptionApiId);
    }
}
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;

namespace ServiceBus.ApiGateway.Infra.Handlers
{
    public class LimitationHandler: ILimitationHandler
    {
        private readonly ILogger _logger;
        private readonly ISubscriptionThrottleService _subscriptionThrottleService;

        public LimitationHandler(ILogger<LimitationHandler> logger, ISubscriptionThrottleService subscriptionThrottleService)
        {
            _logger = logger;
            _subscriptionThrottleService = subscriptionThrottleService;
        }

        public async Task<bool> IsValidRequest(RequestResponseModel requestResponse,SubscriptionModel subscription)
        {
            if (subscription.RequestSubscriptionApi == null)
                throw ServiceBusClientException.NoSubscriptionApiFound(subscription.Id, requestResponse.RequestUri.AbsolutePath);

            if (subscription.RequestSubscriptionApi.IsResponseSignMandatory && string.IsNullOrWhiteSpace(SystemSettings.PrivateKey))
                throw CryptogaphyServerException.ResponseSignPrivateKeyNotExists(subscription.Id, requestResponse.Module.RequestModuleApi.Id);

            if (subscription.RequestSubscriptionApi.IsRequestEncryptionMandatory && string.IsNullOrWhiteSpace(SystemSettings.PrivateKey))
                throw CryptogaphyServerException.EncryptionPrivateKeyNotExists(requestResponse.Client.Id);

            if (subscription.RequestSubscriptionApi.IsResponseEncryptionMandatory && string.IsNullOrWhiteSpace(requestResponse.Client.CryptographyResponsePublicKey))
                throw CryptogaphyServerException.EncryptionPublicKeyNotExists(requestResponse.Client.Id);

            if (!CheckIpLimitation(subscription, requestResponse.RequestSenderIp))
                throw ServiceBusClientException.IpIsNotInRange(requestResponse.RequestSenderIp);

            if (subscription.RequestSubscriptionApi.Port.HasValue && subscription.RequestSubscriptionApi.Port != requestResponse.ServerPort)
                throw ServiceBusClientException.PortIsNotValid(requestResponse.Module.RequestModuleApi.Id, requestResponse.ServerPort, subscription.RequestSubscriptionApi.Port.Value);

            if (SystemSettings.RequestManagerOptions.CheckThrottleLimitations && !await _subscriptionThrottleService.CheckLimitationsAsync(subscription.RequestSubscriptionApi))
                throw ServiceBusClientException.MaximumRequestReached(subscription.Id);

            return true;
        }


        public bool IsIpInRange(string fromIpAddress, string toIpAddress, string clientIp)
        {
            long ipStart = BitConverter.ToInt32(IPAddress.Parse(fromIpAddress).GetAddressBytes().Reverse().ToArray(), 0);

            long ipEnd = BitConverter.ToInt32(IPAddress.Parse(toIpAddress).GetAddressBytes().Reverse().ToArray(), 0);

            long ip = BitConverter.ToInt32(IPAddress.Parse(clientIp).GetAddressBytes().Reverse().ToArray(), 0);

            return ip >= ipStart && ip <= ipEnd;
        }

        #region PrivateMethods

        private bool CheckIpLimitation(SubscriptionModel subscription, string ip)
        {
            if (subscription.SubscriptionIpLimitations == null || !subscription.SubscriptionIpLimitations.Any())
                return true;

            return subscription.SubscriptionIpLimitations.Any(ipLimitation => IsIpInRange(ipLimitation.FromIpAddress, ipLimitation.ToIpAddress, ip));
        }

        #endregion
    }
}

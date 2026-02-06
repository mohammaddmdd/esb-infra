using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Ipg.GetCardInfoFilter
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsNull", 4129);

                if (dispatcherMessage.StaticValues.TryGetValue("ValidApiKeys", out var validApiKeys) && !validApiKeys.SplitString(",").Any(x => x == dispatcherMessage.ApiKey))
                {
                    dispatcherMessage.StaticValues.TryGetValue("Pattern", out var pattern);
                    dispatcherMessage.EndPointResponse = RemoveByPattern(dispatcherMessage.EndPointResponse, pattern);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Method

        private static bool CanRemoveByPattern(DispatcherMessage dispatcherMessage)
        {
            var apiKeys = dispatcherMessage.StaticValues.TryGetValue("ValidApiKeys", out var validApiKeys);
            return !apiKeys || string.IsNullOrWhiteSpace(validApiKeys) || !validApiKeys.SplitString(",").Any(x => x == dispatcherMessage.ApiKey);
        }

        public static string RemoveByPattern(string response, string pattern)
        {
            var jObject = JObject.Parse(response);

            var patterns = pattern.SplitString(",");
            foreach (var item in patterns)
            {
                var token = jObject.SelectToken(item);
                token?.Parent.Remove();
            }

            return jObject.ToString();
        }

        #endregion
    }
}
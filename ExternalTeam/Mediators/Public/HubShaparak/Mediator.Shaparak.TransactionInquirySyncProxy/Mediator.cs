using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Shaparak.TransactionInquirySyncProxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().SingleOrDefault(x => x.Name.ToLower() == "shaparaktid");
                var mappings = dispatcherMessage.ApiOptions["Ex-TransactionInquiryEndpoints"].SplitString(",").ToList();
                if (property != null && !string.IsNullOrEmpty(property.Value.ToSafeString()))
                {
                    var acuirerEndpoint = mappings.FirstOrDefault(x => x.ToLower().Contains("acquirer"));
                    dispatcherMessage.SetEndPoint(acuirerEndpoint, true);
                }
                else
                {
                    var issuerEndpoint = mappings.FirstOrDefault(x => x.ToLower().Contains("issuer"));
                    dispatcherMessage.SetEndPoint(issuerEndpoint, true);
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}


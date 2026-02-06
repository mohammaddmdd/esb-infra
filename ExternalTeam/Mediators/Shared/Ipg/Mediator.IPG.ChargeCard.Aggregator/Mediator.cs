using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.IPG.ChargeCard.Aggregator.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.ChargeCard.Aggregator
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequests = dispatcherMessage.GlobalResponses.Select(a => a.Content.JsonDeserialize<InputRequest>()).ToList();
                                
                var resultList = new List<Result>();
                foreach (var inputRequest in inputRequests)
                {
                    resultList.Add(ResultChargeCard.Set(inputRequest.Message,inputRequest.RsCode,inputRequest.ErrorList,inputRequest.ResultData));
                }

                dispatcherMessage.EndPointResponse = resultList.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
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
    }
}
using Mediator.In.Bi.BatchInquiryCardTransaction.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Bi.BatchInquiryCardTransaction.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extras = dispatcherMessage.GlobalExtra
                    .Where(extra => extra.Keys.FirstOrDefault() == "Response-Mediator.In.Bi.InquiryCardTransaction".ToUpper())
                    .SelectMany(extra => extra.Values)
                    .ToJson()
                    .JsonDeserialize<List<string>>();

                var responses = extras.Select(extra => extra.JsonDeserialize<ResponseModel>()).ToList();
                responses = responses.Where(r => r.RsCode == 1).ToList();
                Message message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, responses);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}

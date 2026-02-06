using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Pichak.IssuerInquiryChequeAggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var responses = dispatcherMessage?.GlobalResponses.Select(a => a.Content.JsonDeserialize<ItemResult>()).ToList();
                var requests = dispatcherMessage.GlobalInputBody.JsonDeserialize<List<RequestModel>>();
                logger.MediatorInFlowData("Req count" + requests.Count);
                logger.MediatorInFlowData("Res count" + responses.Count);
                foreach (var item in responses)
                {
                    var index = responses.IndexOf(item);
                    responses[index].SayadId = requests[index].SayadId;
                    responses[index].BankCode = requests[index].BankCode;

                }
                var message = await requestManager.GetResultMessageByRsCode(1);

                var EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = new List<ItemResult>(),
                };
                EndPointResponse.ResultData.AddRange(responses);
                dispatcherMessage.EndPointResponse = EndPointResponse.ToJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}

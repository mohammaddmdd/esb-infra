using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.TransferRequestAggregator.Models;
using Mediator.Shaparak.TransferRequestAggregator.Shared;
using Newtonsoft.Json.Linq;

namespace Mediator.Shaparak.TransferRequestAggregator
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequests = dispatcherMessage.GlobalResponses.Select(a => a.Content.JsonDeserialize<List<InputRequest>>()).ToList();

                logger.MediatorInFlowData("Res Count" + inputRequests.Count);
                var resultList = new List<Result>();

                foreach (var inputRequest in inputRequests)
                    if (inputRequest.Count > 0)
                        resultList.Add(Result.Set(inputRequest[0].status, inputRequest[0].trackingNumber, inputRequest[0].transactionId, inputRequest[0].registrationDate, inputRequest[0].errors, inputRequests.IndexOf(inputRequest)));

                dispatcherMessage.EndPointResponse = resultList.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }
    }
}
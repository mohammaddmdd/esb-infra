using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;
using Mediator.In.Cor.GetDepositInfo.End.Models;

namespace Mediator.In.Cor.GetDepositInfo.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                string responseModel;
                if (isPod)
                {
                    var podResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT").JsonDeserialize<PodResponseModel>();

                    responseModel = podResponse.IsSuccess ? ResultModel.Set(true, podResponse.Message, podResponse.RsCode, podResponse) : ResultModel.Set(false, podResponse.Message, podResponse.RsCode);
                }
                else
                {
                    responseModel = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                }
                dispatcherMessage.EndPointResponse = responseModel;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}

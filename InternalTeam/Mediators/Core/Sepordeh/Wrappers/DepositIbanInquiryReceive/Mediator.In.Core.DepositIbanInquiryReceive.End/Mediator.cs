using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.DepositIbanInquiryReceive.End.Models;

namespace Mediator.In.Core.DepositIbanInquiryReceive.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                var iban = dispatcherMessage.GetExtraValue<string>("Iban");

                string responseModel;
                if (isPod)
                {
                    var podResponse = dispatcherMessage.GetExtraValue<string>("Response-Mediator.Dgt.PodDgt.GetShebaInfo".ToUpper()).JsonDeserialize<PodResponseModel>();

                    responseModel = podResponse.IsSuccess ?
                        ResultModel.Set(true, podResponse.Message, podResponse.RsCode, iban, podResponse.ResultData.Result) :
                        ResultModel.Set(false, podResponse.Message, podResponse.RsCode);
                }
                else
                    responseModel = dispatcherMessage.GetExtraValue<string>("InquiryIbanResponse");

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

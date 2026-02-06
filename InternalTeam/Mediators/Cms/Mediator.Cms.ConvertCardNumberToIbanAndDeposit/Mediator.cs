using Mediator.Cms.ConvertCardNumberToIbanAndDeposit.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.Cms.ConvertCardNumberToIbanAndDeposit
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result = "";
            var message = await requestManager.GetResultMessageByRsCode(1);
            var isPod = dispatcherMessage.GetExtraValue<string>("IsPod");
            if (isPod == "true")
            {
                var response = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT").JsonDeserialize<PodResultModel>();
                if (response != null)
                {
                    if (!response.IsSuccess)
                        result = new
                        {
                            IsSuccess = response.IsSuccess,
                            response.RsCode,
                            Message = response.Message
                        }.ToJson();
                    else if (response.IsSuccess)
                    {
                        result = new
                        {
                            IsSuccess = true,
                            Message = message.FaMessage,
                            message.RsCode,
                            ResultData = new
                            {
                                DepositNumber = response.ResultData?.PodAccount?.DepositNumber,
                                Iban = response.ResultData?.PodAccount?.Sheba
                            }
                        }.ToJson();
                    }
                }
            }
            else
            {
                var depositNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
                var iban = dispatcherMessage.GetExtraValue<string>("Iban");
                result = new
                {
                    IsSuccess = true,
                    Message = message.FaMessage,
                    message.RsCode,
                    ResultData = new
                    {
                        DepositNumber = depositNumber,
                        Iban = iban
                    }
                }.ToJson();
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

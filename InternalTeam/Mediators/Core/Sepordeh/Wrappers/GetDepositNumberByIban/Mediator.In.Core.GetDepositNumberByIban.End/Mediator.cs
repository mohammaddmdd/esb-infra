using Mediator.In.Core.GetDepositNumberByIban.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetDepositNumberByIban.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var depositNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
                if (string.IsNullOrEmpty(depositNumber))
                {
                    var responseModel = dispatcherMessage
                        .GetExtraValue<string>("Response-Mediator.Ex.Pod.InquiryPodAccount".ToUpper())
                        .JsonDeserialize<ResponseModel>();
                    message = await requestManager.GetResultMessageByRsCode(responseModel.RsCode);
                    if (responseModel.RsCode == 1)
                    {
                        depositNumber = responseModel.ResultData.PodAccount.DepositNumber;
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, depositNumber);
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

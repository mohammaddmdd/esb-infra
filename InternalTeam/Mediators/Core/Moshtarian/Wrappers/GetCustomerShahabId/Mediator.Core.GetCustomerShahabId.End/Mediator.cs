using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Core.GetCustomerShahabId.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.EndPointResponse = dispatcherMessage.GetExtraValue<string>("CustomerDetails");
            var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

            string endpointResponse;
            try
            {
                var message = await requestManager.GetResultMessageByRsCode(model.RsCode);
                if (model.IsSuccess)
                {
                    if (!string.IsNullOrEmpty(nationalId) && model.ResultData.NationalCode != nationalId)
                    {
                        message = await requestManager.GetResultMessageByRsCode(1736);
                        endpointResponse = SetErrorResult(message);
                    }
                    else if (!string.IsNullOrEmpty(model.ResultData.Shahab))
                    {
                        endpointResponse = SetSuccessResult(message, model.ResultData.Shahab);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(2315);
                        endpointResponse = SetSuccessResult(message, model.ResultData.Shahab);
                    }
                }

                else
                    endpointResponse = SetErrorResult(message);
            }
            catch (Exception ex)
            {
               throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessResult(Message message, string shahab)
        {
            if (string.IsNullOrEmpty(shahab))
                return new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();

            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                Shahab = shahab
            }.ToJson();
        }

        private string SetErrorResult(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}

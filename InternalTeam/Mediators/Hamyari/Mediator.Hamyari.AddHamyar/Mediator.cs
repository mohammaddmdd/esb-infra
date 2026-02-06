using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Hamyari.AddHamyar
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json-patch+json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {

                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK && dispatcherMessage.ContentType.ToLower().Contains("text/plain"))
                {
                    var responseModel = dispatcherMessage.EndPointResponse;
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessResult(message, responseModel);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode);
                    endpointResponse = SetUnsuccessResult(message, response.Message);


                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                endpointResponse = SetUnsuccessResult(message, message.FaMessage);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
        }

        private string SetSuccessResult(Message message, string hamyarId)
        {

            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = hamyarId
            }.ToJson();
        }
        private string SetUnsuccessResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }

    }
}

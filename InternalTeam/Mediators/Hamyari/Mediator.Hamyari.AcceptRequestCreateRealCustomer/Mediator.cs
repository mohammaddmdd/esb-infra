using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Hamyari.AcceptRequestCreateRealCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            dispatcherMessage.SecondaryBodyBytes = requestItem.ToJson().ConvertToBytes(); 
            dispatcherMessage.ContentType = "application/json-patch+json";
            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Put; 
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse; 
            if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK && dispatcherMessage.ContentType.ToLower().Contains("text/plain"))
            {
                var customerNumber = dispatcherMessage.EndPointResponse;
                var message = await requestManager.GetResultMessageByRsCode(1);
                endpointResponse = SetSuccessResult(message, customerNumber); 
            }
            else
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());
                endpointResponse = SetErrorResult(message, response.Message); 
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK; 
        }

        private string SetSuccessResult(Message message , string customerNumber)
        {
            return new
            {
                IsSuccess = true, 
                Message = message.FaMessage, 
                message.RsCode,
                CustomerNumber = customerNumber
            }.ToJson(); 
        }
        private string SetErrorResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false, 
                Message = errorMessage, 
                message.RsCode
            }.ToJson(); 
        }
    }
}

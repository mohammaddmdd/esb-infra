using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Hamyari.AddHamyarQarzolhasne
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.RequestHeaders.Add("ClientIP", new[] { dispatcherMessage.ClientIp });

            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                string endpointResponse;
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK
                && dispatcherMessage.ContentType.ToLower().Contains("text/plain"))
                {
                    var supervisorPassword = dispatcherMessage.EndPointResponse;
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessResult(message, supervisorPassword);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());
                    endpointResponse = SetUnSuccessResult(message, response.Message);
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInCastingResponse", 0);
            }

        }
        private string SetSuccessResult(Message message, string password)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = password
            }.ToJson();
        }
        private string SetUnSuccessResult(Message message, string errorMessage)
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

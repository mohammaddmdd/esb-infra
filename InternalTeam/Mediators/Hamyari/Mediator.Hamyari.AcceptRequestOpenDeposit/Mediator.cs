using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Hamyari.AcceptRequestOpenDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            var requestMessage = new
            {
                requestVersion = requestItem.RequestVersion,
                serialNumber = requestItem.SerialNumber
            }.ToJson();
            dispatcherMessage.SecondaryBodyBytes = requestMessage.ConvertToBytes();
            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Put;
            dispatcherMessage.ContentType = "application/json-patch+json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {

                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK && dispatcherMessage.ContentType.ToLower().Contains("text/plain"))
                {
                    var depositNumber = dispatcherMessage.EndPointResponse;
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        DepositNumber = depositNumber,
                    }.ToJson();
                }
                else
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", responseModel.ErrorCode.ToString());
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        responseModel.Message
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("CastingExcepion", 0);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";

        }


    }
}

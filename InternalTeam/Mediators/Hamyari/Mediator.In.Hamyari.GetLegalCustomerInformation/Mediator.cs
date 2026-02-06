using Mediator.In.Hamyari.GetLegalCustomerInformation.Models;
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
using System.Net;


namespace Mediator.In.Hamyari.GetLegalCustomerInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                OutputRequestModel.AddHeaderItem(dispatcherMessage, inputRequestModel);
                OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                   {
                    var successfulResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                      message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, successfulResponseModel);
                   }
                else
                {
                    var failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponse>();
                    message = await requestManager.GetResultMessageByRsCode(1038);
                    message.FaMessage = failedResponseModel != null ? !string.IsNullOrEmpty(failedResponseModel.Message) ?
                        failedResponseModel.Message : message.FaMessage : message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

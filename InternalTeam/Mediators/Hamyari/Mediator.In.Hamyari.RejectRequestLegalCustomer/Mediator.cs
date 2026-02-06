using Mediator.In.Hamyari.RejectRequestLegalCustomer.Models;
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

namespace Mediator.In.Hamyari.RejectRequestLegalCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                OutputRequestModel.AddHeaderItem(dispatcherMessage, inputRequestModel);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel).ConvertToBytes();
                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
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
                ErrorResponseModel errorResponseModel = null;   
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                     message = await requestManager.GetResultMessageByRsCode(1038);
                }
                else
                {
                    errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                     message = await requestManager.GetThirdPartyResultMessages("Hamyari", errorResponseModel?.ErrorCode);
                    if (errorResponseModel?.Message != null)
                        message.FaMessage = errorResponseModel?.Message;

                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, errorResponseModel);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

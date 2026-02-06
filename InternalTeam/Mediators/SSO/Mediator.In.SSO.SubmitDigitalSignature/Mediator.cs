using Mediator.In.SSO.SubmitDigitalSignature.Helpers;
using Mediator.In.SSO.SubmitDigitalSignature.Models;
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

namespace Mediator.In.SSO.SubmitDigitalSignature
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.AccessTokenValidation(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;

                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages("SSO", response?.RSCode.ToSafeString());

                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(response?.ErrorMessage?.Message) ? message.FaMessage : response?.ErrorMessage?.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                        message = await requestManager.GetResultMessageByRsCode(804);

                    else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                        message = await requestManager.GetResultMessageByRsCode(805);

                    else
                        message = await requestManager.GetResultMessageByRsCode(0);

                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}


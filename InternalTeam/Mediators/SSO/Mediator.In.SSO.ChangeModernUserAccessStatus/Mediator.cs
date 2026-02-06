using Mediator.In.SSO.ChangeModernUserAccessStatus.Helpers;
using Mediator.In.SSO.ChangeModernUserAccessStatus.Models;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.SSO.ChangeModernUserAccessStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.ValidateToken(dispatcherMessage);
                OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                ResponseModel responseModel = null;
                if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages("SSO", responseModel?.Code.ToSafeString());
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(3209);
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                }

                if (message.RsCode != 1)
                {

                    if (!string.IsNullOrEmpty(responseModel?.Message))
                    {
                        message.FaMessage = responseModel?.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
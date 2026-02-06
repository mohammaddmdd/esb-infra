using Mediator.In.Core.ShowDepositSignature.Helpers;
using Mediator.In.Core.ShowDepositSignature.Models;
using Mediator.In.Core.ShowDepositSignature.Models.Requests;
using Mediator.In.Core.ShowDepositSignature.Models.Responses;
using Microsoft.Extensions.Logging;
using Polly;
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
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Core.ShowDepositSignature
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.ValidateInputRequestHeader(dispatcherMessage);

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                Validator.ValidateInputRequestBody(inputRequestModel);

                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                dispatcherMessage.ContentType = "application/json";
                Message message;

                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                        message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);

                        if (responseModel.IsSuccess)
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(responseModel.Message))
                            {
                                message.FaMessage = responseModel.Message;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                        return;

                    case HttpStatusCode.RequestTimeout:
                        message = await requestManager.GetResultMessageByRsCode(804);
                        break;

                    case HttpStatusCode.InternalServerError:
                        message = await requestManager.GetResultMessageByRsCode(805);
                        break;

                    case HttpStatusCode.BadRequest:
                        var errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                        message = await requestManager.GetResultMessageByRsCode(1038);

                        if (!string.IsNullOrEmpty(errorResponseModel.Message))
                        {
                            message.FaMessage = errorResponseModel.Message;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;

                    default:
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        message = await requestManager.GetResultMessageByRsCode(0);
                        break;
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

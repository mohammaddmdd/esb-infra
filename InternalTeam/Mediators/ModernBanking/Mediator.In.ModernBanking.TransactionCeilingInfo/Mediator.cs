using Mediator.In.ModernBanking.TransactionCeilingInfo.Helpers;
using Mediator.In.ModernBanking.TransactionCeilingInfo.Models;
using Mediator.In.ModernBanking.TransactionCeilingInfo.Shared;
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
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.AccessTokenValidation(dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.InputContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                    if (responseModel != null && responseModel.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.AuthenticationError);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidValueFormat);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, failedResponseModel);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, failedResponseModel.Code);
                    if (!string.IsNullOrEmpty(failedResponseModel.Message))
                    {
                        message.FaMessage = failedResponseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                dispatcherMessage.ContentType = Consts.ResultContentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", (int)RsCodeType.UnknownError);
            }
        }
    }
}
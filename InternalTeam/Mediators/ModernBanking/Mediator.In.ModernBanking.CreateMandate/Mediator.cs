using Mediator.In.ModernBanking.CreateMandate.Models;
using Mediator.In.ModernBanking.CreateMandate.Healper;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;


namespace Mediator.In.ModernBanking.CreateMandate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                Validator.ValidateToken(dispatcherMessage);
                Validator.ValidateLimitation(dispatcherMessage, requestModel);
                dispatcherMessage.SecondaryBodyBytes = OutputRequest.GenerateRequestBody(requestModel);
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
                dynamic serializeResult = null;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async cancellationToken => serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>())
                        .ExecuteAsync(async () => serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>());

                    if (serializeResult is ResponseModel responseModel)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        var model = serializeResult as ErrorResponseModel;
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1711);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var errorModel = serializeResult as ErrorResponseModel;
                    dispatcherMessage.EndPointResponse = ResultModel.CreateErrorModel(message, errorModel);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    message.FaMessage = !string.IsNullOrEmpty(response?.Title)? response?.Title : message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.CreateErrorModel(message);
                    dispatcherMessage.StatusCode = dispatcherMessage.StatusCode == HttpStatusCode.TooManyRequests ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK;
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
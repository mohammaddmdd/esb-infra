using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using System.Net;
using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Models;
using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Shared;
using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Helper;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                Validator.ValidateToken(dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.GenerateRequestBody(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.Create(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, unsuccessResponseModel.Code);
                    message.FaMessage = string.IsNullOrEmpty(unsuccessResponseModel.Message) ? message.FaMessage : unsuccessResponseModel.Message;
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1650);
                    dispatcherMessage.EndPointResponse = Result.Create(message, null, unsuccessResponseModel);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
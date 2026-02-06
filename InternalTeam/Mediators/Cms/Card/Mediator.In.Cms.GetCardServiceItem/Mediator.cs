using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;
using Mediator.In.Cms.GetCardServiceItem.Models;
using Polly;

namespace Mediator.In.Cms.GetCardServiceItem
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializeResult = null;
            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>())
                .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseVO>());
            if (serializeResult is ResponseModel responseModel)
            {
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.Message))
                        message.FaMessage = responseModel.Message;

                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
            }
            else
            {
                var model = serializeResult as FailedResponseVO;
                var message = await requestManager.GetMessageWithCmsResponse(model?.RsCode, model?.InputData);
                message.FaMessage = !string.IsNullOrEmpty(model.Message) ? model.Message : message.FaMessage;
                dispatcherMessage.EndPointResponse = ResultModel.Set(message);
            }
            dispatcherMessage.ContentType = "application/json";
        }
        #region Private Metohds 
        private Dictionary<string, string> GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            return new Dictionary<string, string>
             {
                   { "serviceName","getCardServiceItemsV2"},
                   { "userName", username},
                   { "password",password},
                   { "cardPAN", requestModel.CardNumber }
             };
        }
        #endregion
    }
}

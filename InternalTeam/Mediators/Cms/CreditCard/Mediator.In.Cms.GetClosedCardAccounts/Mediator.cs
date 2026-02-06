using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.In.Cms.GetClosedCardAccounts.Models;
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

 

namespace Mediator.In.Cms.GetClosedCardAccounts
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GetClosedCardAccountsResponseVO>());

                string endpointResponse;
                if (deserializedResult is GetClosedCardAccountsResponseVO response)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                    endpointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode, response?.CardAccountsList?.ClosedCardAccountVO) : ResultModel.Set(false, response.Message, message.RsCode);
                    
                }
                else
                {
                    var result = deserializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(result.RsCode, result.InputData);
                    message.FaMessage = !string.IsNullOrEmpty(result.Message) ? result.Message : message.FaMessage;
                    endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);

                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods
       
        private Dictionary<string, string> GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            var clientType = dispatcherMessage.ApiOptions["CmsClientType"];
            return new Dictionary<string, string>
                {
                   { "serviceName","getClosedCardAccounts"},
                   { "userName", username},
                   { "password",password},
                   { "fromDate", requestModel.FromDate },
                   { "toDate", requestModel.ToDate },
                   { "clientType", clientType }
                };
        }
      
        #endregion
    }
}
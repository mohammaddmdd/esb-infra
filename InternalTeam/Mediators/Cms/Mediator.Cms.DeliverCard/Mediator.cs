using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.DeliverCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            var options = dispatcherMessage.ApiOptions;
            var cmsUserName = options["CMSHttpUsername"];
            var cmsPassword = options["CMSHttpPassword"];

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                {"serviceName","deliverCard" },
                {"userName",cmsUserName },
                {"password",cmsPassword },
                {"cardPAN",request.CardNumber}
            };

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "text/plain";

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVo>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                dispatcherMessage.EndPointResponse = SetEndpointMessage(message.RsCode, string.IsNullOrWhiteSpace(response.Message) ? message.FaMessage : response.Message, message.RsCode == 1);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = SetEndpointMessage(message.RsCode, message.FaMessage, false);
                logger.MediatorOutFlowCatch(ex.Message, ex);
            }
        }

        private static string SetEndpointMessage(int rsCode, string message, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}

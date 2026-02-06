using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;

namespace Mediator.Cms.PersonalizeCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<Request>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                   {"serviceName","personalizeCard"},
                   {"userName", username},
                   {"password",password},
                   { "cardPAN", model.CardNumber}
            };

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "text/plain";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();

            var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

            if (responseModel.RsCode.ToLower() == "success")
            {
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
            }
            else
            {
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    responseModel.Message

                }.ToJson();
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

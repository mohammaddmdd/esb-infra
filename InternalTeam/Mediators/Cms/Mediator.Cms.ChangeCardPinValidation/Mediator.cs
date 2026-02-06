using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.ChangeCardPinValidation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];

            List<ErrorItem> errorItems = new List<ErrorItem>();
            if (!Enum.IsDefined(typeof(PinTypeEnum), request.PinType))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "PinType" });
            }
            if (!Enum.IsDefined(typeof(PinValidationTypeEnum), request.PinValidationType))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "PinValidationType" });
            }
            if (errorItems is not null && errorItems.Any())
            {
                throw new MediatorException("Invalid input", 1038, errorItems);
            }

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                   {"serviceName","changePinValidationState"},
                   {"userName", username},
                   {"password",password},
                   {"cardPAN", request.CardNumber},
                   {"pinType", ((int)request.PinType).ToString() },
                   {"pinValidationType", ((int)request.PinValidationType).ToString() },

                };

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var response = dispatcherMessage.EndPointResponse;

            dynamic serializedResult = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
              .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ChangePinValidationStateResultVO>());

            if (serializedResult is ChangePinValidationStateResultVO)
            {
                var model = serializedResult as ChangePinValidationStateResultVO;
                if (model.RsCode.ToLower() == "success")
                {
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        model.MobileNumber
                    }.ToJson();

                }
                else
                {
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        model.Message
                    }.ToJson();
                }
            }
            else
            {
                var model = serializedResult as ResponseVO;

                Message message;
                if (model.RsCode.ToLower() == "InvalidInputData".ToLower() &&
                    model.InputData.ToLower() == "CardPAN".ToLower())
                    message = await requestManager.GetResultMessageByRsCode(1675);
                else
                if (model.RsCode.ToLower() == "InvalidInputData".ToLower() &&
                    model.InputData.ToLower() == "General".ToLower())
                    message = await requestManager.GetResultMessageByRsCode(1038);
                else
                    message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);

                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    model.Message

                }.ToJson();
            }
        }
    }
}
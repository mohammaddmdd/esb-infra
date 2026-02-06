using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using System;
using System.Collections.Generic;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.GetListOTPCards
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestModel = requestContent.JsonDeserialize<RequestModel>();

                if (isBadRequest(requestModel))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1147);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        RsCode = message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CMSHttpUsername"];
                var password = mediatorOptions["CMSHttpPassword"];
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                   {"serviceName","getCardsHavingOTP"},
                   {"userName", username},
                   {"password",password},
                   { "mobileNumber", requestModel.MobileNumber}
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

        }

        private bool isBadRequest(RequestModel requestModel)
        {
            return requestModel.MobileNumber.Length != 11 || !requestModel.MobileNumber.StartsWith("0");
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            dynamic serializedResult = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
              .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardWithOTPInfoListVO>());

            if (serializedResult is CardWithOTPInfoListVO)
            {
                var model = serializedResult as CardWithOTPInfoListVO;
                if (model.RsCode.ToLower() == "success")
                {
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                    var cardsList = new List<object>();
                    foreach (var card in model.Cards.CardWithOTPInfoVO)
                    {
                        if (card.Pin2ValidationType == 2 || card.Pin2ValidationType == 3 || card.Pin1ValidationType == 2 || card.Pin1ValidationType == 3)
                        {
                            cardsList.Add(new
                            {
                                Cardnumber = card.CardPAN,
                                card.Pin1ValidationType,
                                card.Pin2ValidationType,
                                card.State,
                                card.Pin2State,
                            });
                        }
                    }
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = cardsList
                    }.ToJson();
                }
            }
            else
            {
                var model = serializedResult as ResponseVO;
                var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = !string.IsNullOrEmpty(model.Message) ? model.Message : message.FaMessage
                }.ToJson();
            }
        }
    }
}

using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.BusinessRuleService.IsValidClientCardNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.Body.JsonDeserialize<RequestModel>();
                var cardNumber = requestModel.CardNumber.Values?.FirstOrDefault()?.ToSafeString();
                var customerNumber = requestModel.CustomerNumber.Values?.FirstOrDefault()?.ToSafeString();

                ValidateRequests(cardNumber, customerNumber);

                var specificError = requestModel.CardNumber.SpecificError;
                var errorStatusCode = requestModel.CardNumber.ErrorStatusCode ?? 400;

                dispatcherMessage.SetExtraValue("CardNumber", cardNumber);
                dispatcherMessage.SetExtraValue("SpecificError", specificError);
                dispatcherMessage.SetExtraValue("ErrorStatusCode", errorStatusCode);

                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(customerNumber);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardsOfCustomerListVO>());

                if (serializedResult is CardsOfCustomerListVO model)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                    if (message.RsCode == 1)
                    {
                        var cardList = model.CardsOfCustomerVOs?.CardsOfCustomerVO?.CardVOs?.CardVO;
                        if (cardList != null)
                        {
                            if (!cardList.Any(x => x.CardPAN == dispatcherMessage.GetExtraValue<string>("CardNumber")))
                            {
                                var specificError = dispatcherMessage.GetExtraValue<string>("SpecificError");
                                if (string.IsNullOrEmpty(specificError))
                                {
                                    message = await requestManager.GetResultMessageByRsCode(3131);
                                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
                                }
                                else
                                {
                                    dispatcherMessage.EndPointResponse = specificError;
                                    dispatcherMessage.IsSuccessStatusCode = false;
                                }
                            }
                        }
                        else
                            await CreateFailedResult(dispatcherMessage, requestManager);
                    }
                    else
                        await CreateFailedResult(dispatcherMessage, requestManager);
                }
                else
                {
                    var result = serializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(result.RsCode, result.InputData);
                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, result.Message, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region Private methods

        private static void ValidateRequests(string cardNumber, string customerNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CardNumber" } });

            if (string.IsNullOrEmpty(customerNumber))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CustomerNumber", ParamPath = "Header" } });
        }

        private Dictionary<string, string> GenerateQueryStringRequest(string customerNumber)
        {
            var username = SystemSettings.RequestManagerOptions.MediatorOptions["CMSHttpUsername"];
            var password = SystemSettings.RequestManagerOptions.MediatorOptions["CMSHttpPassword"];
            return new Dictionary<string, string>
                {
                   {"serviceName","getCustomerCardsList"},
                   {"userName", username},
                   {"password",password},
                   { "customerNumbers", customerNumber }
                };
        }

        private string SetUnsuccessfulResult(DispatcherMessage dispatcher, string message, int rsCode)
        {
            dispatcher.StatusCode = dispatcher.GetExtraValue<int?>("ErrorStatusCode") == null ? HttpStatusCode.BadRequest : (HttpStatusCode)dispatcher.GetExtraValue<int?>("ErrorStatusCode");
            dispatcher.IsSuccessStatusCode = false;

            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }

        private async Task CreateFailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            Message message;
            message = await requestManager.GetResultMessageByRsCode(3156);
            dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
        }


        #endregion
    }
}

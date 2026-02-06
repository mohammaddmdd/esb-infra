using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CmsIng.CardInformationInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var content = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
            var sourceCardNumber = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(content))
                {
                    sourceCardNumber = dispatcherMessage.InputContentType.ToLowerInvariant() == "application/json"
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestObject>().CardPan
                    : XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes)).GetXmlPropValue("sourceCardNumber");
                }
                else
                    sourceCardNumber = content.JsonDeserialize<RequestObject>()?.CardPan;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }

            if (!string.IsNullOrWhiteSpace(sourceCardNumber))
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var querystrings = new Dictionary<string, string>
                        {
                            {"serviceName","getCardInformation" },
                            {"userName",mediatorOptions["CMSHttpUsername"]},
                            {"password",mediatorOptions["CMSHttpPassword"]},
                            {"cardPAN", sourceCardNumber}
                        };

                dispatcherMessage.EndPointModel.QueryStrings = querystrings;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData("HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData("HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                string result;
                dynamic serializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardInfoVO>());

                if (serializedResult is CardInfoVO response)
                {
                    var correctResult = new
                    {
                        response.Message,
                        RsCode = (await requestManager.MapRSCodeCMSToEdgham(response)).ToString(),
                        response.CustomerFullName,
                        response.CardState,
                        response.MainAccountNumber,
                        response.AccountType,
                        NationalCode = response.Nin,
                        response.Address,
                        response.Mobile,
                        response.CardType,
                        response.InputData,
                        SubsidiaryAccountNumbers = response.SubsidiaryAccountNumbers?.String.Select(a=>new subsidariType{ SubsidiaryAccountNumber = a}) ?? new List<subsidariType>()
                    };
                    result = new
                    {
                        IsSuccess = await response.CmsRscodeKeyGenerator() == "Success-General",
                        response.Message,
                        RsCode = (await requestManager.MapRSCodeCMSToEdgham(response)).ToString(),
                        ResultData = correctResult
                    }.ToJson();
                }
                else
                {
                    var generalModel = serializedResult as ResponseVO;
                    result = new
                    {
                        IsSuccess = false,
                        generalModel.Message,
                        RsCode = (await requestManager.MapRSCodeCMSToEdgham(generalModel)).ToString()
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("getCardInfoMediator.CI.WithdrawFreeWayTolls".ToUpperInvariant(), result);
            }
        }

        private class subsidariType
        {
          public string  SubsidiaryAccountNumber { get; set; }
        }

        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = "0"
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

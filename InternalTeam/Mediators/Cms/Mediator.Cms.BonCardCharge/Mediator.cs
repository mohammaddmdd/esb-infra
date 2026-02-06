using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.BonCardCharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var numberOfCardsAllowed = mediatorOptions["MaximumNumberOfBonCardChargeAllowed"].ToSafeInt();
            if (requestModel.CardNumbers.Count > numberOfCardsAllowed || numberOfCardsAllowed == 0)
            {
                var message = await requestManager.GetResultMessageByRsCode(15);
                dispatcherMessage.EndPointResponse = SetUnsuccessResult(message);
            }
            else if (IsBadRequest(requestModel))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = SetUnsuccessResult(message);
            }
            else
            {
                var username = mediatorOptions["CMSHttpUsername"];
                var password = mediatorOptions["CMSHttpPassword"];
                var cardPANs = string.Join("&cardPANs=", requestModel.CardNumbers);
                var amounts = string.Join("&amounts=", requestModel.Amounts);
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                   {"serviceName","chargeOrganizationBonCards"},
                   {"userName", username},
                   {"password",password},
                   {"customerNumber", requestModel.CustomerNumber },
                   {"cardPANs",cardPANs },
                   {"amounts", amounts},
                   {"srcDepositNumber", requestModel.DepositNumber}
                };

                if(string.IsNullOrEmpty(requestModel.OrganizationId))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("organizationCode", requestModel.OrganizationCode);
                else
                    dispatcherMessage.EndPointModel.QueryStrings.Add("organizationId", requestModel.OrganizationId);

                if (string.IsNullOrEmpty(requestModel.RoutingAccountNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("routingAccountId", requestModel.RoutingAccountId.ToString());
                else
                    dispatcherMessage.EndPointModel.QueryStrings.Add("routingAccountNumber", requestModel.RoutingAccountNumber);

                if (!string.IsNullOrEmpty(requestModel.PayFeeAccountNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("payFeeAccountNumber", requestModel.PayFeeAccountNumber);
               
                if (requestModel.FeePayType.HasValue)
                    dispatcherMessage.EndPointModel.QueryStrings.Add("feePayType", requestModel.FeePayType.ToSafeString());

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private bool IsBadRequest(Request requestModel)
        {

            return (string.IsNullOrEmpty(requestModel.OrganizationId) && string.IsNullOrEmpty(requestModel.OrganizationCode)) ||
               (!requestModel.RoutingAccountId.HasValue && string.IsNullOrEmpty(requestModel.RoutingAccountNumber)) ||
               (requestModel.FeePayType == 2 && string.IsNullOrEmpty(requestModel.PayFeeAccountNumber)) ||
                requestModel.CardNumbers.Count != requestModel.Amounts.Count ||
                requestModel.CardNumbers.Count == 0 || requestModel.Amounts.Count == 0 ||
                requestModel.CardNumbers.Any(x => string.IsNullOrEmpty(x)) ||
                requestModel.Amounts.Any(x => string.IsNullOrEmpty(x));
        }

        private static string SetUnsuccessResult(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
            }.ToJson();
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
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
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }
    }
}

using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace Mediator.Cms.ReverseChargeBonCardsByAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).JsonDeserialize<RequestModel>();
                var esbResponse = await request.Validation(request, requestManager, dispatcherMessage.Client);

                if (esbResponse.IsBadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(esbResponse.RsCode);
                    if (message.RsCode == 2138 && !string.IsNullOrEmpty(esbResponse.InvalidAmount))
                        message.FaMessage = string.Format(message.FaMessage, esbResponse.InvalidAmount);

                    dispatcherMessage.EndPointResponse = SetFailedResponse(message.RsCode, message.FaMessage);
                    return;
                }
                var (Success, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
                if (!Success)
                    throw new MediatorException("InvalidTrx", rsCode);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var cardPANs = string.Join("&cardPANs=", request.CardPANs);
                var amounts = string.Join("&amounts=", request.Amounts);

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"serviceName","reverseChargeBonCardsByAmount"},
                    {"userName", mediatorOptions["CMSHttpUsername"]},
                    {"password",mediatorOptions["CMSHttpPassword"]},
                    {"organizationCode",request.OrganizationCode },
                    {"routingAccountNumber",request.RoutingAccountNumber},
                    {"reverseChargeType",request.ReverseChargeType.ToString()},
                    {"destDepositNumber",request.DestDepositNumber??""},
                    {"hotCard",request.HotCard.ToString()},
                    {"transactionId",request.TransactionId},
                    {"cardPANs",cardPANs},
                    {"amounts",amounts},
                    {"deviceIP",request.DeviceIP},
                    {"terminalId",request.TerminalId},
                    {"terminalTypeCode",request.TerminalTypeCode}
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException",ex);
                throw new MediatorException("InFlowException", 0);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                IResponse response = null;

                await Policy<IResponse>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                 .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<SuccessResponseModel>());
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                if (response is SuccessResponseModel successResponse)
                {
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = SetSuccessfullResponse(message, successResponse);
                    else
                        dispatcherMessage.EndPointResponse = SetFailedResponse(message.RsCode, successResponse.Message);
                }
                else
                {
                    var failedResponse = response as FailedResponseModel;
                    dispatcherMessage.EndPointResponse = SetFailedResponse(message.RsCode, failedResponse.Message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private string SetSuccessfullResponse(Message message, SuccessResponseModel successResponse)
        {
            return new
            {
                message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = new
                {
                    successResponse.OrganizationName,
                    successResponse.OrganizationCode,
                    successResponse.TotalDischargeAmount,
                    successResponse.BatchId,
                    DechargeDetail = successResponse.DechargeDetails.Select(d => new
                    {
                        d.Amount,
                        d.CardPAN,
                        d.CardState,
                        d.ErrorMessage,
                        d.ReverseChargeState,
                        d.TrxNumber
                    })
                }
            }.ToJson();
        }

        private string SetFailedResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}

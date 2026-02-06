using Mediator.Core.MainViewDepositTransaction.Helpers;
using Mediator.Core.MainViewDepositTransaction.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.Core.MainViewDepositTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var statementRequest = dispatcherMessage.GetExtraValue<string>("StatementInquiryRequest");
                var (requestItem, isCalledFromAnotherMediator) = !string.IsNullOrEmpty(statementRequest)
                   ? (statementRequest.JsonDeserialize<InputRequestModel>(), true)
                   : (dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>(), false);

                if (string.IsNullOrEmpty(requestItem.DepositNumber))
                {
                    if (isCalledFromAnotherMediator)
                    {
                        var depositNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
                        if (!string.IsNullOrEmpty(depositNumber))
                            requestItem.DepositNumber = depositNumber;
                        else
                        {
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(2941);
                        throw new MediatorException("Invalid Input", 1038,
                            new List<ErrorItem>
                            {
                                new ErrorItem()
                                    {Code = message.RsCode, Desc = message.FaMessage, ParamName = "DepositNumber"}
                            });
                    }
                }

                CommonHelpers.ValidateTransactionAmountRange(requestItem);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, requestItem);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                if (!string.IsNullOrEmpty(requestItem.FromTransactionAmount))
                    dispatcherMessage.SetExtraValue("FromTransactionAmount", requestItem.FromTransactionAmount);
                if (!string.IsNullOrEmpty(requestItem.ToTransactionAmount))
                    dispatcherMessage.SetExtraValue("ToTransactionAmount", requestItem.ToTransactionAmount);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                    return;

                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());
                Message message;
                if (deserializedResult is List depositGeneralInfo)
                {
                    if (depositGeneralInfo != null && depositGeneralInfo.DepositTransactionLogs.Any())
                    {
                        var firstItem = depositGeneralInfo?.DepositTransactionLogs.First();
                        message = await requestManager.GetThirdPartyResultMessages("core", firstItem?.RsCode);
                        if (message.RsCode == 1)
                        {
                            if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("StatementInquiryRequest")))
                                dispatcherMessage.EndPointResponse = ResultModelForStatementInquiryRequest.Create(message, firstItem.Logs?.DepositLogVO);
                            else
                            {
                                if (CommonHelpers.CoreResponseNeedsFilter(dispatcherMessage))
                                    depositGeneralInfo.DepositTransactionLogs = CommonHelpers.Filter(dispatcherMessage, depositGeneralInfo.DepositTransactionLogs);

                                dispatcherMessage.EndPointResponse = ResultModel.Create(message, depositGeneralInfo.DepositTransactionLogs);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(firstItem.ErrorMessage))
                                message.FaMessage = firstItem.ErrorMessage;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var response = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("core", response.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.SetExtraValue("MainViewDepositTransactionResponse", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

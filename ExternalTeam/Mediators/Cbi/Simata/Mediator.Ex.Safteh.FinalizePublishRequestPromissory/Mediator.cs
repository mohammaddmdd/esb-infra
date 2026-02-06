using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Helpers;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var saftehToken = dispatcherMessage.GetExtraValue<string>("SaftehToken");
                var inputRequest = body.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                var requestHeaders = new Dictionary<string, string>
                {
                    { "terminalId",dispatcherMessage.ApiOptions["SaftehTerminalId"] },
                    { "token",saftehToken},
                    { "clientInfo", inputRequest.ClientInfo}
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                var hasAddTrxStatic = dispatcherMessage.StaticValues.TryGetValue("AddTrx", out var addTrx);
                var hasIsInquiryStatic = dispatcherMessage.StaticValues.TryGetValue("IsInquiry", out var isInquiry);
                if (hasAddTrxStatic && addTrx.ToSafeBool())
                {
                    dispatcherMessage.SetExtraValue("SaftehTransactionId", inputRequest.TransactionId);
                    await CreateTransactionAsync(dispatcherMessage, inputRequest, hasIsInquiryStatic && isInquiry.ToSafeBool());
                }

                dispatcherMessage.SetExtraValue("PaymentId", inputRequest.PaymentId);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var rsCodePairs = dispatcherMessage.ApiOptions["Ex-Promissory-RetryRsCodes"].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                var hasAddTrxStatic = dispatcherMessage.StaticValues.TryGetValue("AddTrx", out var addTrx);

                if (retryStatusCodePair == null)
                {
                    if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var hasResCodesOption = dispatcherMessage.ApiOptions.TryGetValue("SimataSuccessResCodes", out string successResCodes);

                    message = response.ResCode == (int)RsCodeType.SuccessResult || (hasResCodesOption ? successResCodes.SplitString(",").ToList().Contains(response.ResCode.ToSafeString()) : false)
                        ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                        : await requestManager.GetThirdPartyResultMessages("Simata", response?.ResCode.ToSafeString());

                    if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ResMessage))
                        message.FaMessage = response?.ResMessage;

                    var paymentId = dispatcherMessage.GetExtraValue<long>("PaymentId");
                    dispatcherMessage.EndPointResponse = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null, paymentId).ToJson();
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.ContentType = "application/json";

                    if (hasAddTrxStatic && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message, response);
                }
                else
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? 0;
                    message = await requestManager.GetResultMessageByRsCode(retryRsCode);
                    if (hasAddTrxStatic && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message);

                    dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private async Task CreateTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest request, bool isInquiry)
        {
            GetTranasctionModel getTransaction = null;
            if (!isInquiry)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", 1038, new List<ErrorItem>() { new ErrorItemWithValue() { Code = getTransaction.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = new List<object> { request.TransactionId } } });
            }

            var transactionObject = FinalizePublishPromissoryTransaction.Set(request);
            var transaction = new Transaction<FinalizePublishPromissoryTransaction>(getTransaction?.TransactionId ?? request.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.FinalizePromissory);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (FinalizePublishPromissoryTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = response?.ResCode.ToString();
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
            transactionObject.PromissoryId = response?.Info?.PromissoryId;
            transactionObject.MultiSignedPdf = response?.Info?.MultiSignedPdf;
        }

        #endregion
    }
}

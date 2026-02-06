using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Safteh.RequestFinalize.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.RequestFinalize.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Safteh.RequestFinalize.Models;
using Mediator.Ex.Safteh.RequestFinalize.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2754
namespace Mediator.Ex.Safteh.RequestFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTokenV3);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SaftehTokenIsNull", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                body ??= dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.PaymentId ??= await cacheService.QueuePopAsync<long>(MediatorConst.SaftehTokenV3);

                var outputRequest = OutputRequest.Create(inputRequest);

                var methodName = string.Format(dispatcherMessage.ApiOptions[MediatorConst.MethodName], inputRequest.RequestId);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.EndPointModel.MethodName = methodName;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                CalculateHeaders(dispatcherMessage, token, inputRequest.ClientInfo);

                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.SaftehTransactionId, inputRequest.TransactionId);
                    await CreateTransactionAsync(dispatcherMessage, inputRequest, dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && isInquiry.ToSafeBool());
                }

                dispatcherMessage.SetExtraValue(MediatorConst.PaymentId, inputRequest.PaymentId);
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
                Result result;
                var rsCodePairs = dispatcherMessage.ApiOptions[MediatorConst.RetryRsCodes].SplitString(",")?.Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                if (retryStatusCodePair is null)
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("SaftehRequestFinalizeResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SaftehRequestFinalizeResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var hasResCodesOption = dispatcherMessage.ApiOptions.TryGetValue("SimataSuccessResCodes", out string successResCodes);

                    message = response.ResCode == (int)RsCodeType.SuccessResult || (hasResCodesOption && successResCodes.SplitString(",").ToList().Contains(response.ResCode.ToSafeString()))
                       ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                       : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString());

                    if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response.ResMessage))
                        message.FaMessage = response.ResMessage;

                    result = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null);

                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message, response);
                }
                else
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? (int)RsCodeType.UnknownError;
                    message = await requestManager.GetResultMessageByRsCode(retryRsCode);
                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message);

                    result = Result.Create(message);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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

        #region Private Method

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string saftehToken, string clientInfo)
        {
            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.Authorization, $"Token {saftehToken}" },
                    { MediatorConst.ClientInfo, clientInfo },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static async Task CreateTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, bool isInquiry)
        {
            GetTranasctionModel getTransaction = null;
            if (!isInquiry)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeType.WrongInputParameters, new List<ErrorItem>() { new ErrorItemWithValue() { Code = getTransaction.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = new List<object> { inputRequest.TransactionId } } });
            }

            var transactionObject = FinalizePromissoryV3Transaction.Set(inputRequest);
            var transaction = new Transaction<FinalizePromissoryV3Transaction>(getTransaction?.TransactionId ?? inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.FinalizePromissoryV3);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (FinalizePromissoryV3Transaction)transaction.TransactionObject;
            transactionObject.ErrorCode = response?.ResCode.ToString();
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.PromissoryId = response?.PromissoryId;
            transactionObject.MultiSignedIssuePdf = response?.MultiSignedIssuePdf;
        }

        #endregion
    }
}
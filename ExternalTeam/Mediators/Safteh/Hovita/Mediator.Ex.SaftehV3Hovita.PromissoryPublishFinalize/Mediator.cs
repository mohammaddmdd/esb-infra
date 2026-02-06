using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Helpers;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehHovitaTokenV3);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("HovitaTokenIsNull", (int)RsCodeTypes.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                body ??= dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var version = dispatcherMessage.StaticValues[MediatorConst.ExSaftehV3HovitaVersion].ToSafeInt();
                inputRequest.Validate(version);

                object outputRequest = version == (int)VersionType.V1 ? OutputRequestV1.Create(inputRequest) :
                                                                        OutputRequestV2.Create(inputRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                CalculateHeaders(dispatcherMessage, inputRequest.ClientInfo, token, dispatcherMessage.ApiOptions[MediatorConst.TerminalIdValue]);

                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.SaftehHovitaTransactionId, inputRequest.TransactionId);

                    var encyptUnSignedPdf = inputRequest.UnSignedPdf.EncryptText(dispatcherMessage.ApiOptions[MediatorConst.SymmetricKey]);

                    await CreateTransactionAsync(dispatcherMessage, inputRequest, encyptUnSignedPdf, dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && isInquiry.ToSafeBool());
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var rsCodePairs = dispatcherMessage.ApiOptions[MediatorConst.RetryRsCodes].SplitString(",")?.Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);

                Result result;
                if (retryStatusCodePair is null)
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("PromissoryPublishFinalizeIsEmpty", (int)RsCodeTypes.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("PromissoryPublishFinalizeIsNull", (int)RsCodeTypes.InvalidServerResponse);

                    Message message;
                    if (response.ResCode.HasValue && response.ResCode == (int)RsCodeTypes.SuccessResult)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else
                    {
                        var mappedUnsuccessRscodes = CommonHelper.GetApiOptionOrStaticVal(dispatcherMessage, MediatorConst.MappedUnsuccessRscodes, "20119:4866")?.SplitString(",").ToList();
                        var foundedResCode = mappedUnsuccessRscodes.FirstOrDefault(x => x.Contains(response.ResCode.ToString()));
                        if (!string.IsNullOrWhiteSpace(foundedResCode))
                            message = await requestManager.GetResultMessageByRsCode(foundedResCode.SplitString(":")[1].ToSafeInt());
                        else
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString());
                    }

                    if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.ResMessage))
                        message.FaMessage = response.ResMessage;

                    result = Result.Create(message, message.RsCode == (int)RsCodeTypes.SuccessResult ? response : null);

                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message, response);
                }
                else
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? (int)RsCodeTypes.UnknownError;
                    var message = await requestManager.GetResultMessageByRsCode(retryRsCode);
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
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }


        #region PrivateMethods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string clientInfo, string token, string terminalId)
        {
            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.TerminalId, terminalId},
                    { MediatorConst.ClientInfo, clientInfo },
                    { MediatorConst.Token, $"{token}" },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static async Task CreateTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string encyptUnSignedPdf, bool isInquiry)
        {
            GetTranasctionModel getTransaction = null;
            if (!isInquiry)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItem>() { new ErrorItemWithValue() { Code = getTransaction.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = new List<object> { inputRequest.TransactionId } } });
            }

            var transactionObject = FinalizePromissoryHovitaV3Transaction.Set(inputRequest, encyptUnSignedPdf);
            var transaction = new Transaction<FinalizePromissoryHovitaV3Transaction>(getTransaction?.TransactionId ?? inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.FinalizePromissoryHovitaV3);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (FinalizePromissoryHovitaV3Transaction)transaction.TransactionObject;
            transactionObject.ErrorCode = response?.ResCode.ToString();
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.PromissoryId = response?.Info?.PromissoryId;
            transactionObject.MultiSignedPdf = response?.Info?.MultiSignedPdf;
        }

        #endregion
    }
}
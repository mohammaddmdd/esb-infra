using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Shared;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Helpers;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels;

//ESBEX-3784
namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTokenKeyName);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("PromissoryPublishFinalizeTokenIsEmpty", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                body ??= dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.PaymentId ??= await cacheService.QueuePopAsync<long>(MediatorConst.SitaadSaftehV1);
                inputRequest.Validate();

                var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeader(dispatcherMessage, pid, apiKey, token, terminalId, inputRequest.ClientInfo);

                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.SitaadSaftehV1TransactionId, inputRequest.TransactionId);

                    var encyptUnSignedPdf = inputRequest.UnSignedPdf.EncryptText(dispatcherMessage.ApiOptions[MediatorConst.SymmetricKey]);

                    await CreateTransactionAsync(dispatcherMessage, inputRequest, encyptUnSignedPdf, dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) && isInquiry.ToSafeBool());
                }

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var rsCodePairs = dispatcherMessage.ApiOptions[MediatorConst.RetryRsCodes].SplitString(",")?.Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                Result result = null;

                if (retryStatusCodePair is null)
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    Message message = null;
                    var innerStatus = response.Result?.Data?.Result?.Status;

                    if (innerStatus != null)
                    {
                        var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                        var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",")
                            : new string[] { "200", "201" };

                        if (successCodes.Contains(innerStatus.StatusCode.ToSafeString()))
                        {
                            var data = response.Result.Data?.Result?.InnerData;
                            if (data == null || string.IsNullOrWhiteSpace(data.ResponseCode))
                            {
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                            }
                            else
                            {
                                if (data.ResponseCode == "1")
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.Create(message, response.Result.Data.Result.InnerData.Info);
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                                        MediatorConst.SourceName, data.ResponseCode);
                                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(data.ResponseMessage))
                                        message.FaMessage = data.ResponseMessage;
                                    result = Result.Create(message, response.Result.Data.Result.InnerData.Info);
                                }
                            }
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                                MediatorConst.ContentType, innerStatus.StatusCode.ToSafeString());
                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                                message.FaMessage = innerStatus.Message;
                            result = Result.Create(message);
                        }
                    }
                    else
                    {
                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                    }

                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.AddTrx, out var addTrx) && addTrx.ToSafeBool())
                        UpdateTransaction(dispatcherMessage, message, response);
                }
                else
                {
                    var retryRsCode = retryStatusCodePair?.LastOrDefault()?.ToSafeInt() ?? (int)RsCodeType.UnknownError;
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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        public static void CalculateHeader(
            DispatcherMessage dispatcherMessage,
            string pid,
            string apiKey,
            string token,
            string terminalId,
            string clientInfo)
        {
            var headerKeyValue = new Dictionary<string, string>
            {
                { MediatorConst.Token, token },
                { MediatorConst.PackageId, pid },
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.TerminalId, terminalId },
                { MediatorConst.ClientInfo, clientInfo },
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static async Task CreateTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string encyptUnSignedPdf, bool isInquiry)
        {
            GetTranasctionModel getTransaction = null;
            var satnaTransactionId = dispatcherMessage.GetExtraValue<string>("Ex-Safteh-SatnaTransactionId");
            dispatcherMessage.UserClaim = satnaTransactionId;
            if (!isInquiry)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeType.WrongInputParameters, new List<ErrorItem>() { new ErrorItemWithValue() { Code = getTransaction.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = new List<object> { inputRequest.TransactionId } } });
            }
                      
            var transactionObject = FinalizePromissoryTransaction.Set(inputRequest, encyptUnSignedPdf);
            var transaction = new Transaction<FinalizePromissoryTransaction>(getTransaction?.TransactionId ?? inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.FinalizePromissoryHovitaV3);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (FinalizePromissoryTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = response?.Result?.Data?.Result?.InnerData?.ResponseCode.ToString();
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.PromissoryId = response?.Result?.Data?.Result?.InnerData?.Info?.PromissoryId;
            transactionObject.MultiSignedPdf = response?.Result?.Data?.Result?.InnerData?.Info?.MultiSignedPdf;
        }

        #endregion
    }
}
using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models;
using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument
{
    /// <summary>
    /// ESBDGT-384,ESBDGT-404, ESBDGT-991
    /// انتقال وجه داخلی
    /// </summary>
    public class Mediator : IMediator
    {
        private IssueDocumentTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName().ToUpper()}");

                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                   dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() : impureInputRequest.JsonDeserialize<InputRequest>();


                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);

                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                    });

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, logger);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                await AddTransactionAsync(dispatcherMessage, inputRequest, transactionModel.TransactionId);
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
                var baseResponse = dispatcherMessage.EndPointResponse?.JsonDeserialize<BaseResponse>();
                if (baseResponse == null)
                    throw new MediatorException("IssueDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = (!baseResponse.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, baseResponse.ErrorCode.ToSafeString());

                var successResponse = new ResponseSuccess();
                if (!baseResponse.HasError.GetValueOrDefault(true))
                    successResponse = JsonConvert.DeserializeObject<ResponseSuccess>(dispatcherMessage.EndPointResponse);
                else
                {
                    var failedResponse = JsonConvert.DeserializeObject<ResponseFailed>(dispatcherMessage.EndPointResponse);
                    if (failedResponse?.Result == null)
                        successResponse = null;
                    else
                    {
                        successResponse.Result = new List<ResponseIssueDocument>
                        {
                            new ResponseIssueDocument { TxNumber = failedResponse.Result }
                        };
                    }
                }

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(baseResponse.ErrorCode.ToSafeString()))
                    message.FaMessage = baseResponse.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(baseResponse?.Message))
                    message.FaMessage = baseResponse.Message;

                //if (baseResponse.ErrorCode == PodErrorCodes.ErrorCode_161)
                //    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);

                var result = Result.Create(message, baseResponse, successResponse, logger);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                if (dispatcherMessage.ApiOptions.TryGetValue(Settings.IsFlowStateFalse, out var isFlowStateFalse) && !string.IsNullOrWhiteSpace(isFlowStateFalse))
                    if (isFlowStateFalse.ToSafeBool() && !result.IsSuccess)
                        dispatcherMessage.FlowState = false;

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName().ToUpper()}", result.ToSafeJson());

                UpdateTransaction(dispatcherMessage, message, baseResponse, successResponse, logger);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string transactionId)
        {
            var issueDocumentTransaction = IssueDocumentTransaction.Create(inputRequest, transactionId);
            var transaction = new Transaction<IssueDocumentTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, issueDocumentTransaction, TransactionKind.PodIssueDocument);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, BaseResponse baseResponse, ResponseSuccess successResponse, ILogger logger)
        {
            var resultItems = successResponse?.Result?.FirstOrDefault();
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (IssueDocumentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message?.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = baseResponse?.ErrorCode;
            transactionObject.ReferenceNumber = baseResponse?.ReferenceNumber;
            transactionObject.IssuanceDate = resultItems?.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger);
            transactionObject.CurrencyCode = resultItems?.Currency?.Code;
            transactionObject.TransactionNumber = resultItems?.TxNumber;
        }
    }
}

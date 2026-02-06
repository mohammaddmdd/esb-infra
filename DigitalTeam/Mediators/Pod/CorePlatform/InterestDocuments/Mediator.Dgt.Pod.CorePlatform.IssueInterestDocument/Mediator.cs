using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Shared;
using Microsoft.Extensions.Logging;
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

namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument
{
    /// <summary>
    /// سرویس ثبت سند تعدیل و پرداخت سود
    /// ESBDGT-801, ESBDGT-871 , ESBDGT-932, ESBDGT-980
    /// </summary>
    public class Mediator : IMediator
    {
        private IssueInterestDocumentTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}"))
                                            ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>()
                                            : dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}").JsonDeserialize<InputRequest>();

                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                    });

                var headers = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, headers);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest ,transactionModel.RequestTransactionId);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                await AddTransactionAsync(dispatcherMessage, inputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("IssueInterestDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                var extraSuccessCode = dispatcherMessage.ApiOptions[Settings.SuccessCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                Message message = new Message();
                var isSuccess = false;

                if (!response.HasError.GetValueOrDefault(true) && response.ErrorCode.ToSafeString() == PodErrorCode.SuccessErrorCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    isSuccess = true;
                }
                //else if (response.HasError.GetValueOrDefault(true) && extraSuccessCode.Contains(response.ErrorCode.ToSafeString()))
                //{
                //    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.IssuedInterestPreviously);
                //    isSuccess = true;
                //}
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());


                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response ,isSuccess, logger).ToSafeJson();
                dispatcherMessage.SetExtraValue(($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName().ToUpper()}"), dispatcherMessage.EndPointResponse);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, response);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region Private Methods

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var issueInterestDocumentTransaction = IssueInterestDocumentTransaction.Create(inputRequest);

            var transaction = new Transaction<IssueInterestDocumentTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, issueInterestDocumentTransaction, TransactionKind.IssueInterestDocument);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (IssueInterestDocumentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
        }

        #endregion
    }
}
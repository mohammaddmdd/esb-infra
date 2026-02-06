using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Shared;
using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Helpers;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument
{
    /// <summary>
    /// ESBDGT-595
    /// ریورس کارمزد تراکنشهای شاپرکی
    /// </summary>
    public class Mediator : IMediator
    {
        private CancelShaparakIssueDocumentTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var checkTranasactionId = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                if (!checkTranasactionId.IsExists)
                {
                    throw new MediatorException("TransactionIdNotExistInDatabase", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError(checkTranasactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                        });
                }

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, inputRequest.RequestTransactionId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                await AddTransactionAsync(dispatcherMessage, inputRequest);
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("CancelShaparakIssueDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true)
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, response, logger);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var cancelShaparakIssueDocumentTransaction = CancelShaparakIssueDocumentTransaction.Create(inputRequest);
            dispatcherMessage.AllowUpdateTranactionState = false;
            var transaction = new Transaction<CancelShaparakIssueDocumentTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, cancelShaparakIssueDocumentTransaction, TransactionKind.PodShaparakIssueDocumentReverse);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response, ILogger logger)
        {
            var firstResultItems = response?.Result?.FirstOrDefault();
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (CancelShaparakIssueDocumentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
            transactionObject.TransactionNumber = firstResultItems?.TxNumber;
            transactionObject.IssuanceDate = firstResultItems?.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger);
            transactionObject.CurrencyCode = firstResultItems?.Currency.Code;
        }
    }
}

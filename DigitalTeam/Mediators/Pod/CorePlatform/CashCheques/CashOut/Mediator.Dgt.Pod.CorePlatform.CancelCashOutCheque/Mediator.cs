using Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque
{
    /// <summary>
    /// ESBDGT-720
    /// سرویس ریورس عملیات نقد دشن چک پادی
    /// </summary>
    public class Mediator : IMediator
    {
        private CashInChequeTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var checkTransactionId = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (!checkTransactionId.IsExists)
                {
                    throw new MediatorException("TransactionIdNotExistInDatabase", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(checkTransactionId.RsCode, "TransactionId", inputRequest.TransactionId)
                    });
                }

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest.RequestTransactionId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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
                    throw new MediatorException("CancelCashOutChequeResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true)
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var cashInChequeTransaction = CashInChequeTransaction.Create(inputRequest);
            dispatcherMessage.AllowUpdateTranactionState = false;
            var transaction = new Transaction<CashInChequeTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, cashInChequeTransaction, TransactionKind.CashOutChequeReverse);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (CashInChequeTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
        }
    }
}
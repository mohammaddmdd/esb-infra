using Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Helpers;
using Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Models;
using Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockCredit
{
    /// <summary>
    /// ESBDGT-830 , ESBDGT-971, ESBDGT-970
    /// سرویس رفع انسداد سپرده پاد
    /// </summary>
    public class Mediator : IMediator
    {
        private UnBlockCreditTransaction transactionObject;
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
                { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.PodToken] },
                { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
            };


                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.UrlEncodeParams = OutputRequest.CreateRequest(inputRequest, transactionModel.RequestTransactionId);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;

                await AddTransactionAsync(dispatcherMessage, inputRequest, transactionModel.TransactionId, ConstVariables.Type);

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
                    throw new MediatorException("UnBlockCreditResponseIsNull", (int)RsCodeTypes.UnknownError);

                var extraSuccessCode = dispatcherMessage.ApiOptions[Settings.SuccessCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                Message message = new Message();
                var isSuccess = false;

                if (!response.HasError.GetValueOrDefault(true) && response.ErrorCode.ToSafeString() == PodErrorCode.SuccessErrorCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    isSuccess = true;
                }
                else if (response.HasError.GetValueOrDefault(true) && extraSuccessCode.Contains(response.ErrorCode.ToSafeString()))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnBlockCreditPreviously);
                    isSuccess = true;
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());


                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;


                var result = Result.Create(message, response, isSuccess);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                if (isSuccess)
                    message.RsCode = (int)RsCodeTypes.SuccessResult;

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName().ToUpper()}", result.ToSafeJson());

                UpdateTransaction(dispatcherMessage, isSuccess, message, response, logger);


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
        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string transactionId, string type)
        {
            var blockCreditTransaction = UnBlockCreditTransaction.Create(inputRequest, transactionId, type);

            var transaction = new Transaction<UnBlockCreditTransaction>(transactionId, dispatcherMessage.ClientId, blockCreditTransaction, TransactionKind.UnBlockCredit);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, bool isSuccess, Message message, Response response, ILogger logger)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (UnBlockCreditTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = isSuccess;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
        }


        #endregion

    }
}

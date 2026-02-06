using Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Models;
using Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.RejectSettlement
{
    /// <summary>
    /// بازگشت(رد) درخواست تسویه
    /// ESBDGT-742 ,ESBDGT-799 ,ESBDGT-851
    /// Successful Conditions : response.Result.GetValueOrDefault(false)
    /// </summary>
    public class Mediator : IMediator
    {
        private RejectSettlementTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrWhiteSpace(inputRequest.OriginalTransactionId)
                    && string.IsNullOrWhiteSpace(inputRequest.SettlementId))
                {
                    var errorList = new List<ErrorItem>() {
                            new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.OriginalTransactionId), ParamPath = nameof(inputRequest.OriginalTransactionId), Values = null },
                            new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.SettlementId), ParamPath = nameof(inputRequest.SettlementId), Values = null }};

                    throw new MediatorException("AllInputRequestPropertiesAreNullOrWhiteSpace", (int)RsCodeTypes.OnePrarameterIsMandatory, errorList);

                }

                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                    });


                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken]},
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Put;

                await AddTransactionAsync(dispatcherMessage, inputRequest, dispatcherMessage.ApiOptions[Settings.Type]);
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
                    throw new MediatorException("RejectSettlementResponseIsNull", (int)RsCodeTypes.UnknownError);

                var extraSuccessCode = dispatcherMessage.ApiOptions[Settings.ExtraSuccessCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                Message message = new Message();
                var isSuccess = false;

                if (!response.HasError.GetValueOrDefault(true) && response.ErrorCode.ToSafeString() == PodErrorCode.SuccessErrorCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    isSuccess = true;
                }
                else if (response.HasError.GetValueOrDefault(true) && extraSuccessCode.Contains(response.ErrorCode.ToSafeString()))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RejectPreviously);
                    isSuccess = true;
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;


                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                if (isSuccess)
                    message.RsCode = 1;

                UpdateTransaction(dispatcherMessage, isSuccess, message, response);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string type)
        {
            var rejectSettlementTransaction = RejectSettlementTransaction.Create(inputRequest, type);

            var transaction = new Transaction<RejectSettlementTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, rejectSettlementTransaction, TransactionKind.RejectSettlement);
            dispatcherMessage.Transactions.Add(transaction);

        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, bool isSuccess, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (RejectSettlementTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = isSuccess;
            transactionObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
        }

        #endregion
    }
}
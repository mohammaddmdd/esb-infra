using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Shared;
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
using HeaderHelper = Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inpureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(inpureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    inpureInputRequest.JsonDeserialize<InputRequest>();

                inputRequest.SetIbanOutputValue(logger);
                inputRequest.SetLetterTitleDefaultValue();
                inputRequest.SetLetterDateDefaultValue();
                inputRequest.SetLetterDescriptionDefaultValue();
                inputRequest.SetPortDefaultValue(dispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue]);

                if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                {
                    var unBlockingTransactionId = await GenerateMiddlePartTransactionId(inputRequest);
                    var generatedTransactionId = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, unBlockingTransactionId);
                    if (generatedTransactionId.IsSuccess)
                        inputRequest.TransactionId = generatedTransactionId.TrxId;
                    else
                        throw new MediatorException("GenerateTransactionIdBySpecialNumber_HadError", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters,ConstVariables.RequestEsbPropTransactionId,null,ConstVariables.RequestEsbPropTransactionId)
                        });
                }
                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] }
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContentTypePlainText;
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
                    throw new MediatorException("PodSiaghResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSiaghSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.UnblockCustomerAccountDuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                UpdateTransaction(dispatcherMessage, message, response);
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

        #region Private Methods

        private async Task<string> GenerateMiddlePartTransactionId(InputRequest inputRequest)
        {
            string middleTransactionIdPart = string.Empty;

            if (string.IsNullOrWhiteSpace(inputRequest.BlockId))
            {
                string organizationPart = inputRequest.Organization == null ? string.Empty : $"{inputRequest.Organization}/";
                string blockLetterNumberPart = string.IsNullOrWhiteSpace(inputRequest.BlockLetterNumber) ? string.Empty : $"{inputRequest.BlockLetterNumber}/";
                string IbanPart = string.IsNullOrWhiteSpace(inputRequest.Iban) ? string.Empty : $"{inputRequest.Iban}/";
                string letterNumberPart = string.IsNullOrWhiteSpace(inputRequest.LetterNumber) ? string.Empty : $"{inputRequest.LetterNumber}";
                middleTransactionIdPart = $"{organizationPart}{blockLetterNumberPart}{IbanPart}{letterNumberPart}";
            }
            else
                middleTransactionIdPart = $"{inputRequest.BlockId}/{inputRequest.LetterNumber}";

            return middleTransactionIdPart;
        }

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var insertedTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
            if (!insertedTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError(insertedTransactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                        });
            var transactionObject = new DepositStateChangesTransaction
            {
                BlockLetterNumber = inputRequest?.BlockLetterNumber,
                LetterNumber = inputRequest?.LetterNumber,
                TransactionId = inputRequest?.TransactionId,
                LetterCause = inputRequest?.LetterCause,
                AccountNumber = inputRequest?.Iban,
                Organization = inputRequest.Organization ?? 0,
                BlockOrUnBlockLetterId = inputRequest?.BlockId,
                Port = inputRequest?.Port,
                TrackingCode = inputRequest?.TrackingCode
            };
            var transaction = new Transaction<DepositStateChangesTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PodUnblockCustomerAccount);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = response.ErrorCode;
        }

        #endregion
    }
}

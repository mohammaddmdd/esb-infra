using Mediator.Dgt.Pod.CorePlatform.BlockAccount.Helpers;
using Mediator.Dgt.PodDgt.BlockAccount.Models;
using Mediator.Dgt.PodDgt.BlockAccount.Shared;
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
using HeaderHelper = Mediator.Dgt.PodDgt.BlockAccount.Helpers.HeaderHelper;

namespace Mediator.Dgt.PodDgt.BlockAccount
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

                inputRequest.SetOutputIban(logger);
                inputRequest.SetWalletDefaultValue(dispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue]);
                inputRequest.SetCurrencyDefaultValue(dispatcherMessage.ApiOptions[ConstVariables.CurrencyDefaultValue]);
                inputRequest.SetTypeDefaultValue(dispatcherMessage.ApiOptions[ConstVariables.TypeDefaultValue]);
                inputRequest.SetLetterDescriptionDefaultValue();
                inputRequest.SetLetterDateDefaultValue();
                inputRequest.SetLetterTitleDefaultValue();
                inputRequest.SetPriorityOfIbanAndUserId();
                inputRequest.SetPortDefaultValue(dispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue]);
                inputRequest.ValidateAmount(dispatcherMessage.ApiOptions[ConstVariables.AmountValidationValue]);

                if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                {
                    var blockingTransactionId = await GenerateMiddlePartTransactionId(inputRequest, dispatcherMessage);
                    var generatedTransactionId = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, blockingTransactionId);
                    if (generatedTransactionId.IsSuccess)
                        inputRequest.TransactionId = generatedTransactionId.TrxId;
                    else
                        throw new MediatorException(ConstVariables.MediatorExceptionGenerateTransactionIdBySpecialNumber_HadError, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError((int)RsCodeTypes.WrongInputParameters,ConstVariables.RequestEsbPropTransactionId,null,ConstVariables.RequestEsbPropTransactionId)
                        });
                }
                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError(transactionModel.RsCode,ConstVariables.TransactionIdPropertyName,inputRequest.TransactionId)
                        });
                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] }
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest, transactionModel.RequestTransactionId);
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
                    throw new MediatorException(ConstVariables.MediatorExceptionPodSiaghResponseIsNull, (int)RsCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSiaghSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.KeyBlockAccountDuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                var transactionObject = GetTransactionObject(dispatcherMessage, message);

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger, transactionObject?.TransactionId).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                UpdateTransaction(message, response, transactionObject);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            DepositStateChangesTransaction transactionObject = new DepositStateChangesTransaction
            {
                Organization = inputRequest.Organization ?? 0,
                BlockLetterNumber = inputRequest?.Number,
                TransactionId = inputRequest?.TransactionId,
                DueDate = inputRequest?.DueDate,
                LetterCause = inputRequest?.BlockLetterCause,
                AccountNumber = (string.IsNullOrWhiteSpace(inputRequest?.Iban) ? inputRequest?.UserId : inputRequest?.Iban),
                BlockAmount = inputRequest?.Amount ?? 0,
                Port = inputRequest?.Port,
                BlockTypes = inputRequest?.Type,
                TrackingCode = inputRequest?.TrackingCode
            };
            var transaction = new Transaction<DepositStateChangesTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PodBlockAccount);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(Message message, Response response, DepositStateChangesTransaction transactionObject)
        {
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = response.ErrorCode;
            transactionObject.BlockOrUnBlockLetterId = (response?.Result?.Id == null ? null : response?.Result?.Id.ToSafeString());
        }

        private async Task<string> GenerateMiddlePartTransactionId(InputRequest inputRequest, DispatcherMessage dispatcherMessage)
        {
            var organizationPart = inputRequest.Organization == null ? dispatcherMessage.ApiOptions[ConstVariables.EmptyOrganizationValue] : inputRequest.Organization.ToSafeString();
            var shebaPart = string.IsNullOrWhiteSpace(inputRequest.Iban) ? inputRequest.UserId : inputRequest.Iban;
            var transactionIdSecondPart = $"{organizationPart}/{inputRequest.Number}/{shebaPart}";
            return transactionIdSecondPart;
        }


        private DepositStateChangesTransaction GetTransactionObject(DispatcherMessage dispatcherMessage, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            return transactionObject;
        }
        #endregion
    }
}

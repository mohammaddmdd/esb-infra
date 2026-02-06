using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Shared;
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
using HeaderHelper = Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = requestContent.JsonDeserialize<InputRequest>();

                inputRequest.SetOutputIban(logger);
                inputRequest.SetPortDefaultValue(dispatcherMessage.ApiOptions["Dgt-PodCorePlatformCancelBlockCustomerAccount-PortDefaultValue"]);

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["Dgt-Siagh-Token"] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions["Dgt-PodCorePlatformCancelBlockCustomerAccount-TokenIssuer"] }
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContentTypePlainText;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                await AddTransactionAsync(requestManager, dispatcherMessage, inputRequest);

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
                    throw new MediatorException("PodReverseSiaghResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages("PodSiagh", response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues["CancelBlockCustomerAccountDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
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

        private async Task AddTransactionAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {

            var checkTranasactionId = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!checkTranasactionId.IsExists)
            {
                throw new MediatorException("CheckInputTrxIdOrBTM", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            ExceptionHelper.GenerateError(checkTranasactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                        });
            }

            DepositStateChangesTransaction transactionObject = new DepositStateChangesTransaction
            {
                TransactionId = checkTranasactionId.TransactionId,
                Organization = inputRequest.LetterOrganization ?? 0,
                AccountNumber = inputRequest.Iban,
                BlockLetterNumber = inputRequest.LetterNumber,
                BlockOrUnBlockLetterId = inputRequest.BlockId,
                Port = inputRequest.Port,
                TrackingCode = inputRequest.TrackingCode
            };
            dispatcherMessage.AllowUpdateTranactionState = false;
            var transaction = new Transaction<DepositStateChangesTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PodBlockAccountReverse);
            dispatcherMessage.Transactions.Add(transaction);
        }
        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = response.ErrorCode;
        }
        #endregion

    }
}

using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models;
using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement
{

    /// <summary>
    /// تسویه
    /// ESBDGT-373, ESBDGT-424, ESBDGT-545 ESBDGT-786 ,ESBDGT-799 ,ESBDGT-819,ESBDGT-820 ,ESBDGT-821,,ESBDGT-919, ESBDGT-999
    /// </summary>
    public class Mediator : IMediator
    {
        private CompleteSettlementTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() : impureInputRequest.JsonDeserialize<InputRequest>();

                string toolCode;
                if (ChecktoolCode(dispatcherMessage))
                    toolCode = dispatcherMessage.GetExtraValue<string>(ConstVariables.ToolCode);
                else
                    throw new MediatorException("InvalidToolCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "ToolCode" } });

                var hasReturnDepositNumberOptions = dispatcherMessage.ApiOptions.TryGetValue(Settings.ReturnDepositNumberOptions, out var returnDepositNumberOptions);
                var hasCurrentBankCode = dispatcherMessage.ApiOptions.TryGetValue(Settings.CurrentBankCode, out var currentBankCode);
                var destinationToolId = inputRequest.DestinationToolId.RemoveIBansIR(logger);
                var returnDepositNumber = inputRequest.ReturnDepositNumber;
                if (hasReturnDepositNumberOptions && hasCurrentBankCode)
                {
                    if (IsCurrentBank(destinationToolId, currentBankCode) && returnDepositNumberOptions.Contains(toolCode))
                    {
                        returnDepositNumber = null;
                    }
                }

                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                    });

                bool isBranch = dispatcherMessage.GetExtraValue<bool>($"{ConstVariables.IsBranch}");


                Dictionary<string, string> requestHeaders = new Dictionary<string, string>();

                if (isBranch)
                {
                    logger.LogInformation("CompleteSettlement is Branch");
                    string podTokenByDotinToken = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PodTokenByDotinToken}");
                    requestHeaders = await SetHeaders(podTokenByDotinToken, dispatcherMessage.ApiOptions[Settings.TokenIssuer]);
                }
                else
                {
                    logger.LogInformation("CompleteSettlement is not Branch");
                    requestHeaders = await SetHeaders(dispatcherMessage.ApiOptions[Settings.PodToken], dispatcherMessage.ApiOptions[Settings.TokenIssuer]);
                }

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);




                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, logger, isBranch, toolCode, returnDepositNumber);
                dispatcherMessage.SetExtraValue("RequestTransactionId", transactionModel.RequestTransactionId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                await AddTransactionAsync(dispatcherMessage, inputRequest, transactionModel.TransactionId, isBranch, toolCode);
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
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("CompleteSettlementResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                                 await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                               : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                dispatcherMessage.FlowState = false;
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

        #region Private Methods

        private async Task<Dictionary<string, string>> SetHeaders(string token, string tokenIssuer)
        {

            Dictionary<string, string> requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, token },//dispatcherMessage.ApiOptions[Settings.PodToken] },
                    { ConstVariables.TokenIssuer, tokenIssuer }//, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
            return requestHeaders;
        }

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string transactionId, bool isBranch, string toolCode)
        {
            var completeSettlementTransaction = CompleteSettlementTransaction.Create(inputRequest, transactionId, isBranch, toolCode);

            var transaction = new Transaction<CompleteSettlementTransaction>(transactionId, dispatcherMessage.ClientId, completeSettlementTransaction, TransactionKind.CompleteSettlement);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response, ILogger logger)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (CompleteSettlementTransaction)transaction.TransactionObject;

            //if (string.IsNullOrEmpty(transactionObject.DetailType))
            //    transactionObject.DetailType = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.DetailType}-{dispatcherMessage.GetMediatorName()}");

            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;

            transactionObject.ReferenceNumber = response?.ReferenceNumber;
            transactionObject.SettlementId = response?.Result?.Id;
            transactionObject.SettlementStatus = response?.Result?.Status;
            transactionObject.DoneDate = response?.Result?.DoneDate.ToSafeDateTime(logger);

        }

        private bool ChecktoolCode(DispatcherMessage dispatcherMessage)
        {
            if (!string.IsNullOrWhiteSpace(dispatcherMessage.GetExtraValue<string>(ConstVariables.ToolCode)))
                return true;
            else
                return false;

        }

        private bool IsCurrentBank(string iban, string currentBankCode)
        {
            return iban.Substring(2, 3) == currentBankCode;
        }

        #endregion
    }
}
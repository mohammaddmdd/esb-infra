using Mediator.Dgt.Pod.CorePlatform.CashInCheque.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CashInCheque.Models;
using Mediator.Dgt.Pod.CorePlatform.CashInCheque.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.CashInCheque.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque
{
    /// <summary>
    /// ESBDGT-696, ESBDGT-924
    ///  سرویس وصول چک
    /// </summary>
    public class Mediator : IMediator
    {
        private CashInChequeTransaction transactionObject;
        private bool isInquiry;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.SourceIban = inputRequest.SourceIban.ReplaceRegex("[i-i r-r I-I R-R]", "", logger);
                inputRequest.DestinationIban = inputRequest.DestinationIban.ReplaceRegex("[i-i r-r I-I R-R]", "", logger);
                isInquiry = inputRequest.IsInquiry.GetValueOrDefault(false);
                logger.LogInformation($"CashInCheque isInquiry:{isInquiry}");

                GetTranasctionModel transactionModel = null;
                if (!isInquiry)
                {
                    transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                    if (!transactionModel.IsSuccess)
                        throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionId, inputRequest.TransactionId)
                    });
                }


                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                var extraInfo = string.Empty;
                if (!string.IsNullOrEmpty(inputRequest.ExtraInfo))
                {
                    var clientId = dispatcherMessage.ApiOptions[Settings.ClientId];
                    var clientName = dispatcherMessage.ApiOptions[Settings.ClientName];

                    extraInfo = GenerateExtraInfo(inputRequest.ExtraInfo, clientId, clientName);
                }

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, inputRequest.TransactionId, extraInfo);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                if (!isInquiry)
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
                    throw new MediatorException("CashInChequeResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = new Message();
                var successRsCodes = dispatcherMessage.StaticValues.GetValueOrDefault(Settings.SuccessRsCodes, string.Empty).ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                var isSuccess = false;

                if (!response.HasError.GetValueOrDefault(true) && response.ErrorCode.ToSafeString() == PodErrorCode.SuccessErrorCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    isSuccess = true;
                }
                else if (response.HasError.GetValueOrDefault(true) && successRsCodes.Contains(response.ErrorCode.ToSafeString()))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.ChequeClearedPreviously);
                    isSuccess = true;
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                IssueDocumentResult issueResult = null;
                if (!isInquiry)
                {
                    var extraInfo = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.IssueDocumentMediator.ToUpper()}");
                    if (!string.IsNullOrWhiteSpace(extraInfo))
                        issueResult = extraInfo.JsonDeserialize<IssueDocumentResult>();
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, issueResult, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                if (!isInquiry)
                {
                    UpdateTransaction(dispatcherMessage, message, response);
                    if (!isSuccess)
                        dispatcherMessage.ReverseActivation = true;
                }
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
            var transaction = new Transaction<CashInChequeTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, cashInChequeTransaction, TransactionKind.CashInCheque);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (CashInChequeTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message?.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.RsCode = message.RsCode;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;
            transactionObject.ReferenceNumber = response?.ReferenceNumber;
        }

        private string GenerateExtraInfo(string extraInfo, string clientId, string clientName)
        {
            var extraInfoDictinary = JsonConvert.DeserializeObject<Dictionary<string, string>>(extraInfo);

            CommonHelper.AddOnNotNullWithStringComparison(extraInfoDictinary, ConstVariables.ClientId, clientId, StringComparison.OrdinalIgnoreCase);
            CommonHelper.AddOnNotNullWithStringComparison(extraInfoDictinary, ConstVariables.ClientName, clientName, StringComparison.OrdinalIgnoreCase);

            return extraInfoDictinary.ToSafeJson();
        }
    }
}
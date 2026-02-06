using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque
{
    /// <summary>
    /// ESBDGT-724, ESBDGT-778, ESBDGT-875, ESBDGT-923
    /// سرویس نقدشوندگی چک
    /// </summary>
    public class Mediator : IMediator
    {
        private CashOutChequeTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.SourceIban = inputRequest.SourceIban.ReplaceRegex("[i-i r-r I-I R-R]", "", logger);
                inputRequest.DestinationIban = inputRequest.DestinationIban.ReplaceRegex("[i-i r-r I-I R-R]", "", logger);

                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionId, inputRequest.TransactionId)
                    });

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

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, extraInfo);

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
                    throw new MediatorException("CashOutChequeResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, response);

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse.ToUpper()}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse.ToSafeString());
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
            var cashOutChequeTransaction = CashOutChequeTransaction.Create(inputRequest);
            var transaction = new Transaction<CashOutChequeTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, cashOutChequeTransaction, TransactionKind.CashOutCheque);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (CashOutChequeTransaction)transaction.TransactionObject;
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
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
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
using System.Linq.Expressions;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc
{
    /// <summary>
    /// پایا مبدا پادی
    /// ESBDGT-859
    /// </summary>
    public class Mediator : IMediator
    {
        private PodSettlementIssueDocTransaction transactionObject;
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



                var token = dispatcherMessage.GetExtraValue<string>(ConstVariables.BusinessPodToken);
                token = string.IsNullOrWhiteSpace(token) ? dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] : token.ToSafeString();


                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token,token},
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);
                logger.LogInformation($"**PodSettlementIssueDoc: token ={token} | UserId={inputRequest.UserId} ");

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Put;

                await AddTransactionAsync(dispatcherMessage, inputRequest, transactionModel.TransactionId);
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
                    throw new MediatorException("PodSettlementIssueDocIsNull", (int)RsCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                                 await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                               : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;

                dispatcherMessage.FlowState = false;
                UpdateTransaction(dispatcherMessage, message, response, logger);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string transactionId/*, string token*/)
        {
            var completeSettlementTransaction = PodSettlementIssueDocTransaction.Create(inputRequest, transactionId);


            var transaction = new Transaction<PodSettlementIssueDocTransaction>(transactionId, dispatcherMessage.ClientId, completeSettlementTransaction, TransactionKind.PodSettlementIssueDoc);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response, ILogger logger)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (PodSettlementIssueDocTransaction)transaction.TransactionObject;

            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = response?.ErrorCode;

            transactionObject.ReferenceNumber = response?.ReferenceNumber;
            transactionObject.SettlementId = response?.Result?.Id;
            transactionObject.SettlementStatus = response?.Result?.Status;
            transactionObject.DoneDate = response?.Result?.DoneDate.ToSafeDateTime(logger);
        }


        #endregion

    }
}

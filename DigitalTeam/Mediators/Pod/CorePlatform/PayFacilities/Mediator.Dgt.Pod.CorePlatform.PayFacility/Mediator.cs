using Mediator.Dgt.Pod.CorePlatform.PayFacility.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PayFacility.Models;
using Mediator.Dgt.Pod.CorePlatform.PayFacility.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.PayFacility.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.PayFacility
{
    /// <summary>
    /// سرویس پرداخت قسط تسهیلات کور داتین
    /// ESBDGT-771 ESBDGT-922
    /// </summary>
    public class Mediator : IMediator
    {
        private PayFacilityTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrEmpty(inputRequest.UserId) && string.IsNullOrEmpty(inputRequest.SourceDepositNumber))
                {
                    throw new MediatorException("InvalidInput", 1038, new List<ErrorItem>() {
                        new ErrorItem { Code = 3064,ParamName = "UserId", ParamPath = "UserId" } ,
                        new ErrorItem { Code = 3064,ParamName= "SourceDepositNumber", ParamPath = "SourceDepositNumber" }});
                }


                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                    {
                        ExceptionHelper.GenerateError(transactionModel.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                    });

                var headers = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodCorePlatformToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, headers);

                var extraInfo = string.Empty;
                if (!string.IsNullOrEmpty(inputRequest.ExtraInfo))
                {
                    var clientId = dispatcherMessage.ApiOptions[Settings.ClientId];
                    var clientName = dispatcherMessage.ApiOptions[Settings.ClientName];

                    extraInfo = GenerateExtraInfo(inputRequest.ExtraInfo, clientId, clientName);
                }

                var bankAccount = dispatcherMessage.ApiOptions[Settings.BankAccount];
                var type = dispatcherMessage.ApiOptions[Settings.Type];

                OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, bankAccount, type, dispatcherMessage, extraInfo);
                //dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                await AddTransactionAsync(dispatcherMessage, inputRequest, bankAccount, type, dispatcherMessage.ApiOptions[Settings.CoreAccountNumber], dispatcherMessage.ApiOptions[Settings.CoreAccountType]);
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
                    throw new MediatorException("PayFacilityResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true) ?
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
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region Private Methods

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string bankAccount, string type, string coreAccountNumber, string coreAccountType)
        {
            var payFacilityTransaction = PayFacilityTransaction.Create(inputRequest, bankAccount, type, coreAccountNumber, coreAccountType, inputRequest.FileNumber, inputRequest.Location, inputRequest.EffectiveDate);

            var transaction = new Transaction<PayFacilityTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, payFacilityTransaction, TransactionKind.PayFacility);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response, ILogger logger)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (PayFacilityTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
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

        #endregion
    }
}
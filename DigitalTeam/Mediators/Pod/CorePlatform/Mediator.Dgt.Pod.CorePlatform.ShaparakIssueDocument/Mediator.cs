using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models;
using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument
{
    /// <summary>
    /// ESBDGT-595 ESBDGT-629 ESBDGT-902
    ///  برداشت کارمزد تراکنشهای شاپرکی
    /// </summary>
    public class Mediator : IMediator
    {
        private ShaparakIssueDocumentTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                bool isFromInput = false;

                if (inputRequest.TransactionType == null || inputRequest.TransactionTypeCodes == null)
                {
                    var transactionType = dispatcherMessage.StaticValues[Settings.TransactionType].ToSafeString();
                    inputRequest.TransactionType = int.TryParse(transactionType, out var type) ? type : null;

                    var transactionTypeCodes = dispatcherMessage.StaticValues[Settings.TransactionTypeCodes].ToSafeString();
                    inputRequest.TransactionTypeCodes = int.TryParse(transactionTypeCodes, out var codes) ? codes : null;

                    isFromInput = false;
                }
                else
                {
                    isFromInput = true;
                }

                //var transactionType = dispatcherMessage.StaticValues[Settings.TransactionType].ToSafeString();
                //var transactionTypeCodes = dispatcherMessage.StaticValues[Settings.TransactionTypeCodes].ToSafeString();

                //inputRequest.TransactionType = int.TryParse(transactionType, out var type) ? type : null;
                //inputRequest.TransactionTypeCodes = int.TryParse(transactionTypeCodes, out var codes) ? codes : null;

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

                var documentItemExtraInfo = string.Empty;
                if (!string.IsNullOrEmpty(inputRequest.DocumentItemExtraInfo)) 
                {
                    var clientId = dispatcherMessage.ApiOptions[Settings.ClientId];
                    var clientName = dispatcherMessage.ApiOptions[Settings.ClientName];

                    documentItemExtraInfo = GenerateDocumentItemExtraInfo(inputRequest.DocumentItemExtraInfo, clientId, clientName);
                }

                if (isFromInput)
                {
                    dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateFromInput(inputRequest, transactionModel.RequestTransactionId, documentItemExtraInfo, logger);
                }
                else
                {
                    dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateFromStatic(inputRequest, transactionModel.RequestTransactionId, documentItemExtraInfo, logger);
                }

                //dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, logger);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                await AddTransactionAsync(dispatcherMessage, inputRequest, transactionModel.TransactionId);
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
                var baseResponse = dispatcherMessage.EndPointResponse?.JsonDeserialize<BaseResponse>();
                if (baseResponse == null)
                    throw new MediatorException("ShaparakIssueDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !baseResponse.HasError.GetValueOrDefault(true)
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, baseResponse.ErrorCode.ToSafeString());

                var successResponse = new ResponseSuccess();
                if (!baseResponse.HasError.GetValueOrDefault(true))
                    successResponse = JsonConvert.DeserializeObject<ResponseSuccess>(dispatcherMessage.EndPointResponse);
                else
                {
                    var failedResponse = JsonConvert.DeserializeObject<ResponseFailed>(dispatcherMessage.EndPointResponse);
                    if (failedResponse?.Result == null)
                        successResponse = null;
                    else
                    {
                        successResponse.Result = new List<ResponseIssueDocument>
                        {
                            new ResponseIssueDocument { TxNumber = failedResponse.Result }
                        };
                    }
                }

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(baseResponse.ErrorCode.ToSafeString()))
                    message.FaMessage = baseResponse.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(baseResponse?.Message))
                    message.FaMessage = baseResponse.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, baseResponse, successResponse, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, baseResponse, successResponse, logger);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string transactionId)
        {
            var shaparakIssueDocumentTransaction = ShaparakIssueDocumentTransaction.Create(inputRequest, transactionId);
            var transaction = new Transaction<ShaparakIssueDocumentTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, shaparakIssueDocumentTransaction, TransactionKind.PodShaparakIssueDocument);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, BaseResponse baseResponse, ResponseSuccess successResponse, ILogger logger)
        {
            var resultItems = successResponse?.Result?.FirstOrDefault();
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (ShaparakIssueDocumentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message?.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message?.FaMessage;
            transactionObject.ErrorCode = baseResponse?.ErrorCode;
            transactionObject.ReferenceNumber = baseResponse?.ReferenceNumber;
            transactionObject.IssuanceDate = resultItems?.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger);
            transactionObject.CurrencyCode = resultItems?.Currency?.Code;
            transactionObject.TransactionNumber = resultItems?.TxNumber;
        }

        private string GenerateDocumentItemExtraInfo(string extraInfo, string clientId, string clientName)
        {
            var extraInfoDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(extraInfo);

            CommonHelper.AddOnNotNullWithStringComparison(extraInfoDictionary, ConstVariables.ClientId, clientId, StringComparison.OrdinalIgnoreCase);
            CommonHelper.AddOnNotNullWithStringComparison(extraInfoDictionary, ConstVariables.ClientName, clientName, StringComparison.OrdinalIgnoreCase);

            return extraInfoDictionary.ToSafeJson();
        }
    }
}
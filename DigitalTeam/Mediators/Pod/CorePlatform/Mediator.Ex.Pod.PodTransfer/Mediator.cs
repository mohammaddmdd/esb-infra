using Mediator.Ex.Pod.PodTransfer.Helper;
using Mediator.Ex.Pod.PodTransfer.Models;
using Mediator.Ex.Pod.PodTransfer.Models.OutputRequestModels;
using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;
using Mediator.Ex.Pod.PodTransfer.Models.ResultModels;
using Mediator.Ex.Pod.PodTransfer.Models.Shared;
using Mediator.Ex.Pod.PodTransfer.Models.TransactionalModels;
using Microsoft.Extensions.Logging;
using Serilog.Core;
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
using System.Linq;
using System.Net;

namespace Mediator.Ex.Pod.PodTransfer
{
    /// <summary>
    /// ESBDGT-586 , ESBDGT-606 , ESBDGT-612 , ESBDGT-807 ,ESBDGT-925 , ESBDGT-928, ESBDGT-960
    /// سرویس انتقال وجه 
    /// </summary>
    public class Mediator : IMediator
    {
        private bool isReversibleFromInput;
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                DetailTypeDto detailTypeDto = new DetailTypeDto();
                InputRequestBase inputRequest;
                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.POD.PODTRANSFER")))
                    inputRequest = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.POD.PODTRANSFER").JsonDeserialize<InputRequestBase>();
                else
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestBase>();

                var transactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!transactionModel.IsSuccess)
                    throw new MediatorException(SharedVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)ResultCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                {
                    ExceptionHelper.GenerateError(transactionModel.RsCode, SharedVariables.TransactionId, inputRequest.TransactionId)
                });

                dispatcherMessage.StaticValues.TryGetValue(Settings.HasReversibleFromInput, out string hasReversibleFromInput);
                if (hasReversibleFromInput.ToSafeBool())
                {
                    dispatcherMessage.Irreversible = !inputRequest.Reversible;
                    isReversibleFromInput = inputRequest.Reversible;
                }

                string detailTypeValue = null;
                if (!string.IsNullOrWhiteSpace(inputRequest.DetailType))
                {
                    detailTypeValue = inputRequest.DetailType.ToSafeString();
                }

                var requestHeaders = new Dictionary<string, string>
                {
                        { SharedVariables.Token, dispatcherMessage.ApiOptions[Settings.PodToken] },
                        { SharedVariables.TokenIssuer, dispatcherMessage.StaticValues[Settings.TokenIssuer] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SharedVariables.ContentTypeUrlEncoded;
                string podWallet = dispatcherMessage.StaticValues[Settings.PodWalet];

                var detailTypeConfigs = dispatcherMessage.ApiOptions[Settings.DetailTypes].ToUpper()
                             .SplitString(",").Select(c => c.SplitString(":"))
                             .ToDictionary(d => d[0], d => d[1]);

                int? detailTypeId = null;
                string detailType = null;
                if (!string.IsNullOrWhiteSpace(inputRequest?.ExtraInfo?.DetailType))
                {
                    if (string.IsNullOrWhiteSpace(inputRequest.DetailType))
                        detailTypeValue = inputRequest.ExtraInfo.DetailType;
                    var selectedDetailType = detailTypeConfigs.FirstOrDefault(x => x.Key.ToUpper() == inputRequest.ExtraInfo.DetailType.ToUpper()).Value;
                    detailTypeDto = await EvaluateDetailType(selectedDetailType, logger);
                    detailTypeId = detailTypeDto.DetailTypeId;
                    detailType = detailTypeDto.DetailType;
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(detailTypeValue))
                    {
                        var cbiDetailType = detailTypeConfigs.FirstOrDefault(x => x.Key.ToUpper() == detailTypeValue.ToSafeString().ToUpper()).Value;
                        detailTypeDto = await EvaluateDetailType(cbiDetailType, logger);
                        detailTypeId = detailTypeDto.DetailTypeId;
                        detailType = detailTypeDto.DetailType;
                        logger.LogInformation($"detailTypeId ={detailTypeId} , detailType = {detailType} has been send when ExtraInfo?.DetailType = IsNullOrWhiteSpace ");
                    }
                }

                string extraInfoJson = OutputExtraInfo.Create(inputRequest.ExtraInfo, detailTypeId, detailType)?.ToSafeJson();
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest, transactionModel.RequestTransactionId, extraInfoJson, podWallet, detailTypeValue);
                dispatcherMessage.StaticValues.TryGetValue(Settings.PodTransferV2Ids, out string podTransferV2Ids);

                if (string.IsNullOrWhiteSpace(podTransferV2Ids))
                    await AddTransactionAsync(dispatcherMessage, inputRequest, detailTypeValue, logger);
                else if(podTransferV2Ids.Split(',').ToList().Contains(dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id.ToSafeString()))
                {
                    await AddTransactionAsync(dispatcherMessage, inputRequest, detailTypeValue, logger, TransactionKind.PodTransferMoneyV2);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = new Message();

                bool inquiryState = false;
                dispatcherMessage.StaticValues.TryGetValue(Settings.HasInquiryState, out string hasInquiryState);

                if (!string.IsNullOrWhiteSpace(hasInquiryState))
                    inquiryState = hasInquiryState.ToSafeBool();

                if (inquiryState)
                {

                    if (dispatcherMessage.StatusCode != HttpStatusCode.RequestTimeout)
                        await ResponseHandler(dispatcherMessage, message, requestManager);
                    else
                    {
                        dispatcherMessage.SetExtraValue(SharedVariables.HasRetry, true);
                    }


                }
                else
                {
                    dispatcherMessage.MediatorIndex += 1;
                    dispatcherMessage.SetExtraValue(SharedVariables.HasRetry, false);
                    await ResponseHandler(dispatcherMessage, message, requestManager);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }

        #region private methods

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequestBase inputRequest, string detaileType, ILogger logger, TransactionKind trxKind = TransactionKind.PodTransferMoney)
        {
            logger.LogInformation($"TransactionKind:{trxKind},{trxKind.ToSafeInt()}");
            var transactionObject = PodTransferMoneyTransaction.Create(inputRequest, detaileType, logger);
            var transaction = new Transaction<PodTransferMoneyTransaction>(inputRequest.TransactionId, dispatcherMessage.Client.Id, transactionObject, trxKind);
            dispatcherMessage.Transactions.Add(transaction);
        }


        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Response response, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (PodTransferMoneyTransaction)transaction.TransactionObject;

            transactionObject.IsSuccess = message.RsCode == (int)ResultCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transactionObject.ErrorCode = response.ErrorCode;
            transactionObject.ReferenceNumber = response.ReferenceNumber;

            transactionObject.UniqueId = response.Result?.UniqueId;
            transactionObject.TransferTransactionId = response.Result?.Id;
            transactionObject.TransferDate = response.Result?.TransferDate.ToSafeDateTime();
            transactionObject.RequestDate = response.Result?.RequestDate.ToSafeDateTime();
            transactionObject.Type = response.Result?.Type;
            transactionObject.CancelDate = response.Result?.CancelDate.ToSafeDateTime();
            transactionObject.UserId = response.Result?.DestUserSrv?.Id;
            transactionObject.ProfileUserId = response.Result?.CustomerProfileSrv?.UserId;
            transactionObject.Status = response.Result?.Status;
            transactionObject.PodDescription = response.Result?.Description;
        }

        private async Task ResponseHandler(DispatcherMessage dispatcherMessage, Message message, IRequestManager requestManager)
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
            if (response == null)
                throw new MediatorException("PodTransferResponseNull", (int)ResultCodeTypes.UnknownError);

            message = !response.HasError.GetValueOrDefault(true)
                            ? await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult)
                            : await requestManager.GetThirdPartyResultMessages(SharedVariables.ThirdPartySourceName, response.ErrorCode.ToSafeString());

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                message.FaMessage = response.Message.ToSafeString();

            if (message.RsCode == (int)ResultCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorCode.ToSafeString()))
                message.FaMessage = response.Message;
            bool isSuccess = message.RsCode == (int)ResultCodeTypes.SuccessResult;
            dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
            dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.POD.PODTRANSFER", dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = SharedVariables.ContentTypeApplicationJson;
            UpdateTransaction(dispatcherMessage, response, message);

            if (!isSuccess && isReversibleFromInput)
                dispatcherMessage.FlowState = false;
        }

        private async Task<DetailTypeDto> EvaluateDetailType(string detailType, ILogger logger)
        {
            logger.LogInformation($"EvaluateDetailType start detailType{detailType}");

            DetailTypeDto detailTypeDto = new DetailTypeDto();

            if (!string.IsNullOrWhiteSpace(detailType))
            {
                var detailTypeParts = detailType?.Split('_');
                if (detailTypeParts.Count() == 2)
                {
                    detailTypeDto.DetailTypeId = detailTypeParts[0].ToSafeInt();
                    detailTypeDto.DetailType = detailTypeParts[1];
                }
                else
                {
                    detailTypeDto.DetailTypeId = null;
                    detailTypeDto.DetailType = null;
                }
            }
            else
            {
                detailTypeDto.DetailTypeId = null;
                detailTypeDto.DetailType = null;
            }
            logger.LogInformation($"EvaluateDetailType end detailType{detailType}");
            return detailTypeDto;
        }

        #endregion
    }
}
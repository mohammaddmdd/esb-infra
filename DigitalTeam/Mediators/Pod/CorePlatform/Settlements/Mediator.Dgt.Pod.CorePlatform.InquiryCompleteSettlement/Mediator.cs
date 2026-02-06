using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.TransactionModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Shared;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.X509;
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
using System.Net;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement
{
    /// <summary>
    /// تسویه
    /// ESBDGT-373, ESBDGT-398, ESBDGT-424, ESBDGT-474,ESBDGT-545 ,ESBDGT-799, ESBDGT-840
    /// </summary>
    public class Mediator : IMediator
    {
        private CompleteSettlementTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}")?.ToSafeString();
                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() : impureInputRequest.JsonDeserialize<InputRequest>();

                dispatcherMessage.SetExtraValue($"{ConstVariables.TransactionId}_{dispatcherMessage.GetMediatorName()}", inputRequest.TransactionId);


                if (inputRequest.Size.IsSizeExceed(dispatcherMessage.ApiOptions[Settings.MaxSize].ToSafeInt()))
                    throw new MediatorException(ConstVariables.MaxSizeError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertySize, ConstVariables.PropertySize, null));


                Dictionary<string, string> requestHeaders = new Dictionary<string, string>();
                requestHeaders = await SetHeaders(dispatcherMessage.ApiOptions[Settings.PodToken], dispatcherMessage.ApiOptions[Settings.TokenIssuer]);

                HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                string requestTransactionId = null;
                GetTranasctionModel tranasctionModel = null;
                if (dispatcherMessage.ModuleApiSteps.Count == 1)
                {
                    tranasctionModel = await requestManager.GetRequestTransactionId(dispatcherMessage, inputRequest.TransactionId, TransactionKind.CompleteSettlement);
                    requestTransactionId = tranasctionModel.RequestTransactionId;
                }
                else
                    requestTransactionId = dispatcherMessage.GetExtraValue<string>("RequestTransactionId");

                //if (string.IsNullOrWhiteSpace(requestTransactionId))
                //    inputRequest.Size = 0;

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, requestTransactionId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                var transactionId = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.TransactionId}_{dispatcherMessage.GetMediatorName()}");
                //var isImpure = dispatcherMessage.GetExtraValue<bool?>(ConstVariables.HasInquiryCompleteSettlement)?.ToSafeBool();
                var isImpure = dispatcherMessage.MediatorIndex >= 1 ? true : false;
                logger.LogInformation($"isImpure:{isImpure},TransactionId:{transactionId} ");
                Message message = new Message();
                Response response = null;

                if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                {
                    logger.LogInformation($"T/O-ed TransactionId:{transactionId} StatusCode:{dispatcherMessage.StatusCode}");
                    if (!isImpure)
                    {
                        logger.LogInformation($"its PureCall of InquiryCompleteSettlement");
                        throw new MediatorException("InquiryCompleteSettlementResponseIsNull", (int)RsCodeTypes.UnknownError);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RequestTimeOut);
                        response = CreateResposne(transactionId);
                    }
                }
                else if (dispatcherMessage.StatusCode >= HttpStatusCode.InternalServerError)
                {
                    logger.LogInformation($"InternalServerError TransactionId:{transactionId} StatusCode:{dispatcherMessage.StatusCode}");

                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, ConstVariables.InternalServerErrorCode);
                    response = CreateResposne(transactionId);
                }
                else if (dispatcherMessage.StatusCode >= HttpStatusCode.BadRequest && dispatcherMessage.StatusCode < HttpStatusCode.InternalServerError)
                {
                    logger.LogInformation($"BadRequest TransactionId:{transactionId} StatusCode:{dispatcherMessage.StatusCode}");

                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, ConstVariables.BadRequestCode);
                    response = CreateResposne(transactionId);

                }
                else
                {
                    response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("InquiryCompleteSettlementResponseIsNull", (int)RsCodeTypes.UnknownError);

                    if (!response.HasError.GetValueOrDefault(true))
                    {
                        if ((response.Result?.Any()).GetValueOrDefault(false))
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        else
                        {
                            response = CreateResposne(transactionId);
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                        }
                    }
                    else
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());
                }
                if (dispatcherMessage.GetExtraValue<bool>(ConstVariables.CommingFromInquiry))
                {
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral);
                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse.ToSafeString());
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
        private Response CreateResposne(string transactionId, Message message = null)
        {

            Response response = new Response()
            {
                Result = new List<ResponseSettlement>
                                {
                                    new ResponseSettlement
                                    {
                                        UniqueId = transactionId
                                    }
                                }
            };
            return response;
        }


        #endregion
    }
}
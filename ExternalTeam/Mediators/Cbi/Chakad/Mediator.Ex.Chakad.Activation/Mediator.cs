using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.Activation.Models;
using Mediator.Ex.Chakad.Activation.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Chakad.Activation.Helpers.HeaderHelper;
using Mediator.Ex.Chakad.Activation.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Jose;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System.Security.Cryptography.X509Certificates;
using Mediator.Ex.Chakad.Activation.Helpers;

namespace Mediator.Ex.Chakad.Activation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Set(inputRequest);

                await CalculateHeaderAsync(dispatcherMessage, logger, requestManager, outputRequest.ToJson());

                dispatcherMessage.StaticValues.TryGetValue(ActivationConst.IsRetryNotif, out var IsRetryNotif);

                await CreateTransaction(dispatcherMessage, inputRequest, IsRetryNotif?.ToSafeBool() ?? false);

                dispatcherMessage.SetExtraValue("InputRequest", inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = ActivationConst.ApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                Result result;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(ActivationConst.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    result = Result.Set(message, requestTraceId);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    UpdateTransaction(dispatcherMessage, result);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout || dispatcherMessage.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout ? 804 : 805);
                    result = Result.Set(message);

                    UpdateTransaction(dispatcherMessage, result);
                    dispatcherMessage.StaticValues.TryGetValue(ActivationConst.IsRetryNotif, out var IsRetryNotif);
                    if (IsRetryNotif == null || !IsRetryNotif.ToSafeBool())
                    {
                        var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>(ActivationConst.InputRequest);
                        FillRequestHeaders(dispatcherMessage, inputRequest);
                        CreateNotification(dispatcherMessage, inputRequest.ToJson());
                    }
                    dispatcherMessage.AllowUpdateTranactionState = false;
                }
                else
                {
                    var failed = await BuildFailedResult(dispatcherMessage, requestManager, requestTraceId);
                    result = failed.Result;
                    UpdateTransaction(dispatcherMessage, failed.Result, failed.Response);
                }

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = ActivationConst.ApplicationJson;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region PrivateMethods

        private async Task CalculateHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string chakadReq)
        {
            var auth = $"{dispatcherMessage.ApiOptions[ActivationConst.Username]}:{dispatcherMessage.ApiOptions[ActivationConst.Password]}";

            var payload = dispatcherMessage.GetExtraValue<string>(ActivationConst.ChakadSignHeaderPayload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", (int)RsCodeTypes.UnknownError);
            payload += chakadReq;

            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            var headersDictionary = new Dictionary<string, string>()
            {
                { ActivationConst.Authorization, $"{ActivationConst.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { ActivationConst.XJwsSignature , signature }
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);

        }

        private async Task<(Result Result, BaseFailedResponse Response)> BuildFailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseFailedResponse response = null;
            Policy<BaseFailedResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(ActivationConst.ResourceName, response?.ErrorCode);

            switch (response)
            {
                case FailedResponse failedResponse:
                    {
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
                case FailedValidationResponse failedValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.WrongInputParameters);
                        var errors = CreateErrorList(failedValidation, errorMessage);
                        result = Result.Set(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
            }
            return (result, response);
        }

        private List<ErrorItem> CreateErrorList(FailedValidationResponse failedResponse, Message errorMessage)
        {
            if (failedResponse?.ErrorMessage == null || !failedResponse.ErrorMessage.Any())
                return null;
            var errorList = failedResponse.ErrorMessage.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();
            return errorList;
        }

        private async Task CreateTransaction(DispatcherMessage dispatcherMessage, InputRequest inputRequest, bool IsRetryNotif)
        {
            GetTranasctionModel getTransaction = null;
            if (!IsRetryNotif)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", (int)RsCodeTypes.WrongInputParameters);
            }
            else
                dispatcherMessage.TransactionId = inputRequest.TransactionId;

            var transactionObject = ChakadActivationTransaction.Set(inputRequest);
            var transaction = new Transaction<ChakadActivationTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.ChakadActivation);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Result result, BaseFailedResponse failedResponse = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = result.RsCode;

            var transactionObject = (ChakadActivationTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = failedResponse?.ErrorCode;
            transactionObject.IsSuccess = result.IsSuccess;
            transactionObject.Message = result.Message;
        }
        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var chakadPfx = CommonHelper.GetConfig(dispatcherMessage, "ChakadPfx");
                var chakadCertPass = CommonHelper.GetConfig(dispatcherMessage, "ChakadCertPass");
                var rawPfx = Convert.FromBase64String(chakadPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    chakadCertPass,
                    X509KeyStorageFlags.Exportable
                );
                var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);


                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };
                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);
                return token;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GenerateJwtExc");
                throw;
            }

        }

        private void CreateNotification(DispatcherMessage dispatcherMessage, string inputRequest)
        {

            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest,
                NotifKind = NotificationKind.ChakadActivation,
                RetryCount = 0
            };
            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void FillRequestHeaders(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            inputRequest.RequestHeaders = new Dictionary<string, string>();
            var chakadHeaders = dispatcherMessage.ApiOptions[ActivationConst.ChakadHeaders].SplitString(",").ToList();
            foreach (var item in chakadHeaders)
            {
                var header = dispatcherMessage.RequestHeaders.Where(x => x.Key == item).FirstOrDefault();
                if (header.Key != null)
                    inputRequest.RequestHeaders.Add(header.Key, header.Value.FirstOrDefault());
            }
        }

        #endregion
    }
}

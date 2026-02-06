using Jose;
using System.Net;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.ChequeIssue.Models;
using Mediator.Ex.Chakad.ChequeIssue.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Security.Cryptography.X509Certificates;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;
using Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels;
using Polly;

//ESBEX-2699
namespace Mediator.Ex.Chakad.ChequeIssue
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
                inputRequest.ValidateRequest();

                var outputRequest = OutputRequest.Create(inputRequest).ToJson();

                CalculateHeaderReqAsync(dispatcherMessage, logger, outputRequest);

                var createTrxId = CommonHelper.GetConfig(dispatcherMessage, "Ex-Chakad-WithCreateTrxId").ToSafeBool();
                if (createTrxId)
                {
                    if (string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                    {
                        var (isSuccess, tid) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, inputRequest.Cheque.SayadId, DateTime.Now);
                        if (!isSuccess)
                            throw new MediatorException("WrongInputParameters", 1038);

                        inputRequest.TransactionId = tid;
                    }

                    dispatcherMessage.StaticValues.TryGetValue("IsRetryNotif", out var IsRetryNotif);
                    await CreateTransaction(dispatcherMessage, inputRequest, IsRetryNotif?.ToSafeBool() ?? false);
                }

                dispatcherMessage.SetExtraValue("InputRequest", inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                Result result;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();
                
                var createTrxId = CommonHelper.GetConfig(dispatcherMessage, "Ex-Chakad-WithCreateTrxId").ToSafeBool();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    result = Result.Set(message, requestTraceId);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;

                    if (createTrxId)
                        UpdateTransaction(dispatcherMessage, result);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout || dispatcherMessage.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout ? 804 : 805);
                    result = Result.Set(message);

                    if (createTrxId)
                    {
                        UpdateTransaction(dispatcherMessage, result);
                        dispatcherMessage.StaticValues.TryGetValue("IsRetryNotif", out var IsRetryNotif);
                        if (IsRetryNotif == null || !IsRetryNotif.ToSafeBool())
                        {
                            var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                            FillRequestHeaders(dispatcherMessage, inputRequest);
                            CreateNotification(dispatcherMessage, inputRequest.ToJson());
                        }
                        dispatcherMessage.AllowUpdateTranactionState = false;
                    }
                }
                else
                {
                    var failed = await BuildFailedResult(dispatcherMessage, requestManager, requestTraceId);
                    result = failed.Result;

                    if (createTrxId)
                        UpdateTransaction(dispatcherMessage, failed.Result, failed.Response);
               }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, string chakadReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("ChakadSignHeaderPayload");
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);
            payload += chakadReq;

            CalculateSignHeaderAsync(dispatcherMessage, logger, payload);
            CalculateAuthHeader(dispatcherMessage);
        }

        private static void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"))
                dispatcherMessage.RequestHeaders.Add("x-jws-signature", new[] { signature });
            else
                dispatcherMessage.RequestHeaders["x-jws-signature"] = new[] { signature };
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

        private static void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["ChakadUserName"]}:{dispatcherMessage.ApiOptions["ChakadPassword"]}";
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }

        private static async Task<(Result Result, BaseFailedResponse Response)> BuildFailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseFailedResponse response = null;
            Policy<BaseFailedResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

            var message = await requestManager.GetThirdPartyResultMessages("Chakad", response?.ErrorCode);   
            
            dispatcherMessage.SetExtraValue($"Ex-Chakad-ErrorCode", response?.ErrorCode);

            switch (response)
            {
                case FailedResponse failedResponse:
                    {
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
                case FailedValidationResponse failedValidationResponse:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode(1038);
                        result = Result.SetFailedResponse(failedValidationResponse, errorMessage, message, requestTraceId);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode(0);
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
            }
            return (result, response);
        }

        private static async Task CreateTransaction(DispatcherMessage dispatcherMessage, InputRequest inputRequest, bool IsRetryNotif)
        {
            GetTranasctionModel getTransaction = null;
            if (!IsRetryNotif)
            {
                getTransaction = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!getTransaction.IsSuccess)
                    throw new MediatorException("CheckInputTidOrBTM", 1038);
            }
            else
                dispatcherMessage.TransactionId = inputRequest.TransactionId;

            var transactionObject = ChakadChequeIssueTransaction.Set(inputRequest);
            var transaction = new Transaction<ChakadChequeIssueTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.ChakadChequeIssue);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Result result, BaseFailedResponse failedResponse = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = result.RsCode;

            var transactionObject = (ChakadChequeIssueTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = failedResponse?.ErrorCode;
            transactionObject.IsSuccess = result.IsSuccess;
            transactionObject.Message = result.Message;
        }

        private static void CreateNotification(DispatcherMessage dispatcherMessage, string inputRequest)
        {
            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest,
                NotifKind = NotificationKind.ChakadChequeIssue,
                RetryCount = 0
            };

            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void FillRequestHeaders(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            inputRequest.RequestHeaders = new Dictionary<string, string>();
            var chakadHeaders = dispatcherMessage.ApiOptions["ChakadHeaders"].SplitString(",").ToList();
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

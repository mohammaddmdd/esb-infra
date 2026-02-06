using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Harim.Issuer.v2.Wrapper.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Harim.Issuer.v2.Wrapper.Helpers;
using Mediator.Harim.Issuer.v2.Wrapper.Models;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Mediator.Harim.Issuer.v2.Wrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputBody = dispatcherMessage.BodyBytes.ConvertToString();
                InputRequest inputRequest;
                try
                {
                    inputRequest = inputBody.JsonDeserializeUnsafe<InputRequest>();
                    dispatcherMessage.SetExtraValue("CorrelationId", inputRequest.CorrelationId);
                    dispatcherMessage.SetExtraValue("Trace", inputRequest.Trace);
                }
                catch (Exception ex)
                {
                    logger.MediatorInFlowCatch(ex.Message, ex);
                    throw new MediatorException("Invalid json format", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid json", ParamName = string.Empty } }, new object[] { "Code", "INVALID_JSON" });
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("Signature"))
                    throw new MediatorException("\"Signature\" header required in request header", 401, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = string.Empty, ParamName = string.Empty } }, new object[] { "Code", "SIGNATURE_HEADERS_NOT_FOUND" });

                else if (!dispatcherMessage.RequestHeaders.ContainsKey("SignedHeaders"))
                    throw new MediatorException("\"SignedHeaders\" header required in request header", 401, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = string.Empty, ParamName = string.Empty } }, new object[] { "Code", "SIGNED_HEADERS_NOT_FOUND" });

                else if (!dispatcherMessage.RequestHeaders.ContainsKey("host"))
                    throw new MediatorException("\"host\" header required in request header", 401);

                inputRequest.Validate();

                var checkSign = dispatcherMessage.ApiOptions.TryGetValue("Ex-HarimIssuerV2-UseVerifySign", out var UseVerifySign);
                var verifyResult = requestManager.VerifyHarimSign(dispatcherMessage, "/rest/v2/harim/requestOtp", (await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId)).PublicKey);
                if ((checkSign && UseVerifySign.ToSafeBool() && !verifyResult) || (!checkSign && !verifyResult))
                    throw new MediatorException("\"Signature\" header is not valid", 401, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = string.Empty, ParamName = string.Empty } }, new object[] { "Code", "INVALID_SIGNATURE" });

                byte[] inputOtpRequestDataBody;
                try
                {
                    inputOtpRequestDataBody = EncryptionHelper.DecryptAes(inputRequest.EncOtpRequestData, dispatcherMessage.ApiOptions["HarimIssuaryPrivateKeyPem"], logger);
                }
                catch (Exception ex)
                {
                    logger.MediatorInFlowCatch(ex.Message, ex);
                    throw new MediatorException("cryptography error", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "cryptography error", ParamName = "encOtpRequestData" } }, new object[] { "Code", "CRYPTOGRAPHY_ERROR" });
                }

                var inputOtpRequestData = inputOtpRequestDataBody.ConvertToString().JsonDeserialize<InputOtpRequestData>();
                dispatcherMessage.SetExtraValue("CardNumber", inputOtpRequestData.CardInfo.Pan);
                inputOtpRequestData.Validate();
                var step = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex];
                var isPod = dispatcherMessage.ApiOptions["BankName"] == "Pasargad"
                    && dispatcherMessage.ApiOptions.TryGetValue("PodProductList", out var podProductList)
                    && !string.IsNullOrEmpty(podProductList)
                    && podProductList.Split(',').ToList().Contains(inputOtpRequestData.CardInfo.Pan.Substring(6, 2));
                dispatcherMessage.SetExtraValue("IsPodOtp", isPod);

                var redisKey = $@"Otp:{inputOtpRequestData.CardInfo.Pan}";
                dispatcherMessage.SetExtraValue("RedisKeyOtp", redisKey);

                var hasCacheEnable = dispatcherMessage.ApiOptions.TryGetValue("Ex-Otp-CacheEnable", out var isCacheEnable);
                if (hasCacheEnable && isCacheEnable.ToSafeBool())
                {
                    var cacheResult = await requestManager.GetCachedRequest(redisKey, true);
                    if (!string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        step.StepRunningKind = StepRunningKind.Async;
                        dispatcherMessage.SetExtraValue("RedisValueOtp", cacheResult.Response);
                    }
                    else
                        step.StepRunningKind = StepRunningKind.Sync;
                }
                else
                    step.StepRunningKind = StepRunningKind.Sync;

                dispatcherMessage.SetExtraValue("StepRunningKind", step.StepRunningKind.ToString());
                var outputRequest = OutputRequest.Set(inputRequest, inputOtpRequestData);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Invalid credential", 401, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "Invalid credential", ParamName = string.Empty } }, new object[] { "Code", "INVALID_CREDENTIAL" });
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var redisValueOtp = dispatcherMessage.GetExtraValue<string>("RedisValueOtp");
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPodOtp");
                var cardNumber = dispatcherMessage.GetExtraValue<string>("CardNumber");
                var trace = dispatcherMessage.GetExtraValue<string>("Trace");
                var correlationId = dispatcherMessage.GetExtraValue<string>("CorrelationId");
                var stepRunningKind = dispatcherMessage.GetExtraValue<string>("StepRunningKind");
                var useQueue = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-UseCmsQueue");
                var validCardNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-ValidCardNumber");

                var sendByQueue = useQueue.ToLower() switch
                {
                    "pod" when isPod => true,
                    "core" when !isPod => true,
                    "all" => true,
                    "true" => true,
                    _ => !string.IsNullOrWhiteSpace(validCardNum) && validCardNum.SplitString(",").ToList().Any(x => !string.IsNullOrWhiteSpace(x) && x.Equals(cardNumber))
                };

                if (!string.IsNullOrEmpty(redisValueOtp))
                {
                    var dateTime = DateTime.Now;
                    var dataValidUntilTimestampValue = $"{dateTime.Year}-{dateTime.Month.ToString().PadLeft(2, '0')}-{dateTime.Day.ToString().PadLeft(2, '0')}T{dateTime.Hour.ToString().PadLeft(2, '0')}:{dateTime.Minute.ToString().PadLeft(2, '0')}:{dateTime.Second.ToString().PadLeft(2, '0')}+0000";
                    var result = SuccessResult.Set
                       (status: 0,
                       description: "Operation successfull",
                       trace: trace,
                       correlationId: correlationId,
                       dataValidUntilTimestamp: dataValidUntilTimestampValue,
                       type: "TEXT_TO_CARDHOLDER",
                       value: redisValueOtp.Substring(0, 4) + "*****" + redisValueOtp.Substring(redisValueOtp.Length - 2, 2)
                       );
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.IsSuccessStatusCode = true;
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                    logger.LogInformation($"OtpResult FromCache: True - SendByQueue: {sendByQueue} - Running: {stepRunningKind} - IsPod: {isPod} - StatusCode: {(int)dispatcherMessage.StatusCode} - ResTime: {dispatcherMessage?.RequestResponse?.EsbResponseTimes.Trim(',') ?? "0"} - Trace: {trace} - CoId: {correlationId} - Pan: {cardNumber}");
                }
                else
                {
                    logger.LogInformation($"OtpResult FromCache: False - SendByQueue: {sendByQueue} - Running: {stepRunningKind} - IsPod: {isPod} - StatusCode: {(int)dispatcherMessage.StatusCode} - ResTime: {dispatcherMessage?.RequestResponse?.EsbResponseTimes.Trim(',') ?? "0"} - Trace: {trace} - CoId: {correlationId} - Pan: {cardNumber}");
                    var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
                    if (response.IsSuccess)
                    {
                        var result = SuccessResult.Set
                            (status: 0,
                            description: "Operation successfull",
                            trace: trace,
                            correlationId: correlationId,
                            dataValidUntilTimestamp: response.ResultData.DataValidUntilTimestamp,
                            type: "TEXT_TO_CARDHOLDER",
                            value: response.ResultData.Mobile.Substring(0, 4) + "*****" + response.ResultData.Mobile.Substring(response.ResultData.Mobile.Length - 2, 2)
                            );
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.IsSuccessStatusCode = true;
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.ContentType = "application/json";
                    }
                    else
                        throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
                }
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
            }
        }
    }
}

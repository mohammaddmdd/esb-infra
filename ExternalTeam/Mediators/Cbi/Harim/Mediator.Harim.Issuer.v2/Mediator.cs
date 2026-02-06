using System;
using System.IO;
using Apache.NMS;
using System.Net;
using System.Xml.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Mediator.Harim.Issuer.v2.Models;
using Mediator.Harim.Issuer.v2.Shares;
using Mediator.Harim.Issuer.v2.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Harim.Issuer.v2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Harim.Issuer.v2
{
    public class Mediator : IMediator
    {
        public Mediator()
        {
            Card.GetCards();
        }

        private static long requestCount = 0;
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputBody = dispatcherMessage.BodyBytes.ConvertToString();
                var mediatorConfiguration = MediatorConfiguration.Create(dispatcherMessage.ApiOptions);

                InputRequest inputRequest;
                try
                {
                    inputRequest = inputBody.JsonDeserializeUnsafe<InputRequest>();
                    dispatcherMessage.SetExtraValue("correlationId", inputRequest.CorrelationId);
                    dispatcherMessage.SetExtraValue("trace", inputRequest.Trace);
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

                else
                {
                    inputRequest.Validate();

                    var checkSign = dispatcherMessage.ApiOptions.TryGetValue("Ex-HarimIssuerV2-UseVerifySign", out var UseVerifySign);

                    var verifyResult = requestManager.VerifyHarimSign(dispatcherMessage, "/rest/v2/harim/requestOtp", (await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId)).PublicKey);

                    //if (!verifyResult)
                    if ((checkSign && UseVerifySign.ToSafeBool() && !verifyResult) || (!checkSign && !verifyResult))
                        throw new MediatorException("\"Signature\" header is not valid", 401, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = string.Empty, ParamName = string.Empty } }, new object[] { "Code", "INVALID_SIGNATURE" });
                    else
                    {
                        byte[] inputOtpRequestDataBody;
                        try
                        {
                            if (mediatorConfiguration.UseHarimEncryptionByPem)
                                inputOtpRequestDataBody = EncryptionHelper.DecryptAes(inputRequest.EncOtpRequestData, mediatorConfiguration.HarimIssuaryPrivateKeyPem, logger);
                            else
                                inputOtpRequestDataBody = await requestManager.Decrypt(
                                        new EncryptedMessage
                                        {
                                            EncryptedAesKey = CommonHelper.StringToByteArray(inputRequest.EncOtpRequestData.encryptedKey),
                                            EncryptedData = CommonHelper.StringToByteArray(inputRequest.EncOtpRequestData.encryptedData),
                                            AesIv = CommonHelper.StringToByteArray(inputRequest.EncOtpRequestData.iv)
                                        }, mediatorConfiguration.HarimIssuaryPrivateKey);
                        }
                        catch (Exception ex)
                        {
                            logger.MediatorInFlowCatch(ex.Message, ex);
                            throw new MediatorException("cryptography error", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "cryptography error", ParamName = "encOtpRequestData" } }, new object[] { "Code", "CRYPTOGRAPHY_ERROR" });
                        }

                        var inputOtpRequestData = inputOtpRequestDataBody.ConvertToString().JsonDeserialize<InputOtpRequestData>();
                        dispatcherMessage.SetExtraValue("CardNumber", inputOtpRequestData.CardInfo.Pan);
                        inputOtpRequestData.Validate();

                        //logger.MediatorInFlowData($"otpRequestData.cardInfo.pan: {otpRequestData.cardInfo.pan}, taavonTosanBin: {taavonTosanBin}");

                        #region Tosan

                        if (!string.IsNullOrWhiteSpace(mediatorConfiguration.TaavonTosanBin) && inputOtpRequestData.CardInfo.Pan.StartsWith(mediatorConfiguration.TaavonTosanBin))
                        {

                            logger.MediatorInFlowData($"TosanSection:{inputOtpRequestData.ToSafeJson()}");

                            dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorConfiguration.TosanHarimZone) };

                            dispatcherMessage.EndPointModel.EndPointUri = mediatorConfiguration.TosanHarimUrl;
                            dispatcherMessage.EndPointModel.MethodName = "/rest/v1/harim/requestOtp";
                            var tosanOtpRequest = OutputOtpRequestData.Set(inputOtpRequestData);
                            var tosanOtpRequestData = tosanOtpRequest.ToJson().ConvertToBytes();

                            EncOtpRequestData encryptedCardInfo;

                            try
                            {
                                if (mediatorConfiguration.UseHarimEncryptionByPem)
                                    encryptedCardInfo = EncryptionHelper.EncryptAes(tosanOtpRequestData, mediatorConfiguration.HarimTosanPublicPem, logger);
                                else
                                    encryptedCardInfo = await requestManager.Encrypt(tosanOtpRequestData, mediatorConfiguration.HarimTosanPublic);
                            }
                            catch (Exception ex)
                            {
                                logger.MediatorInFlowCatch(ex.Message, ex);
                                throw new MediatorException("cryptography error", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "cryptography error", ParamName = "encOtpRequestData" } }, new object[] { "Code", "CRYPTOGRAPHY_ERROR" });
                            }

                            var outputRequest = OutputRequest.Set(inputRequest, encryptedCardInfo);

                            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                            var authorizationHeader = GenerateBasicAuth(mediatorConfiguration.TosanSharedSecret, mediatorConfiguration.TosanHarimUserName);

                            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]> { { "host", new[] { mediatorConfiguration.TosanHostName } } };

                            requestManager.SetHarimSignature(dispatcherMessage, mediatorConfiguration.HarimTosanPrivate, null, new[] { "ClientIP", "Accept-Version" });

                            dispatcherMessage.RequestHeaders.Add("Accept-Version", new[] { "3" });
                            dispatcherMessage.RequestHeaders.Add("Authorization", new[] { authorizationHeader });
                            dispatcherMessage.RequestHeaders.Add("Accept", new[] { "application/json" });

                            //logger.MediatorInFlowData($"Sending detail to Tosan: Body: Headers: {dispatcherMessage.RequestHeaders.Select(a=>new {a.Key,a.Value }).ToJson()}");
                            dispatcherMessage.SetExtraValue("MethodType", MethodType.Tosan);
                        }

                        #endregion

                        #region Issuer

                        else
                        {
                            //if (requestItem.prCode.ToSafeString().ToSafeInt() == 46)
                            //    requestItem.prCode = "40";

                            /* if (mediatorConfiguration.BankName == "Pasargad")
                             {
                                 var podProductList = mediatorConfiguration.PodProductList;
                                 if (podProductList.Contains(inputOtpRequestData.CardInfo.Pan.Substring(6, 2)))
                                     mediatorConfiguration.CmsUrl = mediatorConfiguration.PodCmsUrl;
                             }*/
                            var isPod = mediatorConfiguration.BankName == "Pasargad" && mediatorConfiguration.PodProductList.Contains(inputOtpRequestData.CardInfo.Pan.Substring(6, 2));
                            if (isPod)
                                mediatorConfiguration.CmsUrl = mediatorConfiguration.PodCmsUrl;


                            if (inputOtpRequestData.CardInfo == null)
                                throw new Exception("otpRequestData.cardInfo is null");

                            var useQueue = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-UseCmsQueue");
                            var validCardNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-ValidCardNumber");

                            var sendByQueue = useQueue.ToLower() switch
                            {
                                "pod" when isPod => true,
                                "core" when !isPod => true,
                                "all" => true,
                                "true" => true,
                                _ => !string.IsNullOrWhiteSpace(validCardNum) && validCardNum.SplitString(",").ToList().Any(x => !string.IsNullOrWhiteSpace(x) && x.Equals(inputOtpRequestData.CardInfo.Pan))
                            };

                            var percentage = CommonHelper.GetConfig(dispatcherMessage, "Ex-Harim-RequestPercentage");
                            if (sendByQueue && !string.IsNullOrEmpty(percentage))
                            {
                                Interlocked.Increment(ref requestCount);
                                sendByQueue = requestCount % percentage.ToSafeLong() == 0;
                            }

                            dispatcherMessage.SetExtraValue("sendByQueue", sendByQueue);
                            logger.LogInformation($"RequestOtpSendType sendByQueue: {sendByQueue} isPod: {isPod} useQueue:{useQueue} percentage: {percentage} reqCount: {requestCount}");

                            if (sendByQueue)
                            {
                                var queueConfig = isPod ? QueueConfig.CreatePod(dispatcherMessage) : QueueConfig.Create(dispatcherMessage);
                                logger.LogInformation($"QueueConfig ConnectionName: {queueConfig.ConnectionName} - WriteQueue: {queueConfig.WriteQueue} - ReadQueue: {queueConfig.ReadQueue}.");
                                var outputRequest = CmsIssuerQueueOutputRequest.Create(inputRequest, inputOtpRequestData);
                                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                                requestId: dispatcherMessage.RequestId,
                                connectionName: queueConfig.ConnectionName,
                                connectionUriString: queueConfig.ConnectionUri,
                                content: outputRequest.ToSafeJson(),
                                writeQueue: queueConfig.WriteQueue,
                                readQueue: queueConfig.ReadQueue,
                                isAsync: false,
                                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                                consumerListenerIsActive: true,
                                readWriteMode: QueueRequestReadWrite.TextMessage,
                                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                                username: queueConfig.Username,
                                password: queueConfig.Password
                                );

                                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>
                                {
                                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "generateOTP")
                                };
                            }
                            else
                            {
                                var outputRequest = CmsOutputRequest.Set(inputRequest, inputOtpRequestData, mediatorConfiguration);
                                dispatcherMessage.EndPointModel.EndPointUri = outputRequest;
                                //var cards = await requestManager.GetMediatorServiceOption("TestOlgu");

                                //if (cards != null)
                                //{
                                //    if (!cards.Contains(otpRequestData.cardInfo.pan))
                                //        dispatcherMessage.EndPointModel.EndPointUri = $"{cmsUrl}?serviceName=generateOTP&" +
                                //                                                      $"userName={cmsHttpUsername}&" +
                                //                                                      $"password={cmsHttpPassword}&" +
                                //                                                      $"cardPAN={otpRequestData.cardInfo.pan}&" +
                                //                                                      $"trace={requestItem.trace}&" +
                                //                                                      $"amount={requestItem.amount}&" +
                                //                                                      $"cardAcceptorName={requestItem.cardAcceptorName}";
                                //}

                            }

                            dispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
                            dispatcherMessage.EndPointModel.MethodName = string.Empty;
                            dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                            dispatcherMessage.HttpMethod = HttpMethodType.Get;
                        }

                        #endregion

                        dispatcherMessage.SetExtraValue("requestItem", inputRequest);
                    }
                }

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

            if (dispatcherMessage.ApiOptions.TryGetValue("HarimTestMode", out var useHarimTestMode) && useHarimTestMode.ToSafeBool())
            {
                var dateTime = DateTime.Now;
                var dataValidUntilTimestampValue = $"{dateTime.Year}-{dateTime.Month.ToString().PadLeft(2, '0')}-{dateTime.Day.ToString().PadLeft(2, '0')}T{dateTime.Hour.ToString().PadLeft(2, '0')}:{dateTime.Minute.ToString().PadLeft(2, '0')}:{dateTime.Second.ToString().PadLeft(2, '0')}+0000";

                var result = SuccessResult.Set
                                         (status: 0,
                                         description: "Operation successfull",
                                         trace: dispatcherMessage.GetExtraValue<string>("trace"),
                                         correlationId: dispatcherMessage.GetExtraValue<string>("correlationId"),
                                         dataValidUntilTimestamp: dataValidUntilTimestampValue,
                                         type: "TEXT_TO_CARDHOLDER",
                                         value: 0912 + "*****" + 21
                                         );

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.GetExtraValue<MethodType>("MethodType") == MethodType.Tosan)
                {
                    logger.LogInformation($"Response from tosan is: {dispatcherMessage.EndPointResponse}");
                    return;
                }

                var cardNum = dispatcherMessage.GetExtraValue<string>("CardNumber");

                if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                {
                    var phoneNum = Card.GetPhoneNumber(cardNum);

                    logger.LogInformation($"Fetched phoneNum: {phoneNum}");

                    if (string.IsNullOrWhiteSpace(phoneNum) || phoneNum == "0")
                        throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });

                    var dateTime = DateTime.Now;
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.IsSuccessStatusCode = true;

                    var dataValidUntilTimestampValue = $"{dateTime.Year}-{dateTime.Month.ToString().PadLeft(2, '0')}-{dateTime.Day.ToString().PadLeft(2, '0')}T{dateTime.Hour.ToString().PadLeft(2, '0')}:{dateTime.Minute.ToString().PadLeft(2, '0')}:{dateTime.Second.ToString().PadLeft(2, '0')}+0000";

                    var result = SuccessResult.Set
                        (status: 0,
                        description: "Operation successfull",
                        trace: dispatcherMessage.GetExtraValue<string>("trace"),
                        correlationId: dispatcherMessage.GetExtraValue<string>("correlationId"),
                        dataValidUntilTimestamp: dataValidUntilTimestampValue,
                        type: "TEXT_TO_CARDHOLDER",
                        value: phoneNum.Substring(0, 4) + "*****" + phoneNum.Substring(phoneNum.Length - 2, 2)
                        );

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    var sendByQueue = dispatcherMessage.GetExtraValue<bool>("sendByQueue");
                    logger.LogInformation($"sendByQueue: {sendByQueue}");
                    if (sendByQueue)
                    {

                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<CmsQueueResponse>();
                        CreateResultFromCmsQueueResponse(dispatcherMessage, logger, response, cardNum);
                    }
                    else
                    {
                        var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.EndPointResponse.ConvertToBytes()));
                        var response = Response.Set(xmlElement);

                        if (response.RsCode == "Success" && response.InputData == "General")
                        {
                            if (!string.IsNullOrWhiteSpace(response.DataValidUntilTimestamp) && response.DataValidUntilTimestamp.Contains("++"))
                            {
                                var splitedDate = response.DataValidUntilTimestamp.Replace("++", "").Split('+');
                                splitedDate[1] = splitedDate[1].Replace(":", "");
                                response.DataValidUntilTimestamp = splitedDate[0] + splitedDate[1];
                            }

                            _ = Card.UpdateValue(cardNum, response.MobileNumber);
                            var result = SuccessResult.Set
                                (status: 0,
                                description: "Operation successfull",
                                trace: dispatcherMessage.GetExtraValue<string>("trace"),
                                correlationId: dispatcherMessage.GetExtraValue<string>("correlationId"),
                                dataValidUntilTimestamp: response.DataValidUntilTimestamp,
                                type: "TEXT_TO_CARDHOLDER",
                                value: response.MobileNumber.Substring(0, 4) + "*****" + response.MobileNumber.Substring(response.MobileNumber.Length - 2, 2)
                                );
                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        }
                        else
                        {
                            logger.LogWarning(message: $"CmsResponseUnsuccess,RsCode:{response.RsCode}-InputData:{response.InputData}");
                            throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
                        }
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
            }
        }

        #region PrivateMethods
        private static void CreateResultFromCmsQueueResponse(DispatcherMessage dispatcherMessage, ILogger logger, CmsQueueResponse response, string cardNum)
        {
            if (response.ServiceRsCode == (int)CMSRsCodeType.Success && response.ServiceRsCodeString == "Success")
            {
                if (!string.IsNullOrWhiteSpace(response.DataValidUntilTimestamp) && response.DataValidUntilTimestamp.Contains("++"))
                {
                    var splitedDate = response.DataValidUntilTimestamp.Replace("++", "").Split('+');
                    splitedDate[1] = splitedDate[1].Replace(":", "");
                    response.DataValidUntilTimestamp = splitedDate[0] + splitedDate[1];
                }

                _ = Card.UpdateValue(cardNum, response.MobileNumber);
                var result = SuccessResult.Set
                    (status: 0,
                    description: "Operation successfull",
                    trace: dispatcherMessage.GetExtraValue<string>("trace"),
                    correlationId: dispatcherMessage.GetExtraValue<string>("correlationId"),
                    dataValidUntilTimestamp: response.DataValidUntilTimestamp,
                    type: "TEXT_TO_CARDHOLDER",
                    value: response.MobileNumber.Substring(0, 4) + "*****" + response.MobileNumber.Substring(response.MobileNumber.Length - 2, 2)
                    );
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            else
            {
                logger.LogWarning(message: $"CmsQueueResponseUnsuccess,ServiceRsCode:{response.ServiceRsCode}-ServiceRsCodeString:{response.ServiceRsCodeString}");
                throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
            }
        }
        public static string GenerateBasicAuth(string sharedSecret, string harimUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((harimUserName + ":" + password).ConvertToBytes())}";
            return authorization;
        }

        #endregion
    }
}

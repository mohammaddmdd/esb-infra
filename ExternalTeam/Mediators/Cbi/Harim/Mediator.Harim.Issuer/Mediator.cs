using System;
using System.IO;
using System.Xml.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using Mediator.Harim.Issuer.Models;
using Microsoft.Extensions.Logging;
using Mediator.Harim.Issuer.Shares;
using Mediator.Harim.Issuer.Helpers;
using Mediator.Harim.Issuer.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Apache.NMS;

namespace Mediator.Harim.Issuer
{
    public class Mediator : IMediator
    {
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
                    var publicKey = (await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId)).PublicKey;
                    var verifyResult = requestManager.VerifyHarimSign(dispatcherMessage, "/rest/v1/harim/requestOtp", publicKey);
                    if (!verifyResult)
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
                        inputOtpRequestData.Validate();

                        //logger.MediatorInFlowData($"otpRequestData.cardInfo.pan: {otpRequestData.cardInfo.pan}, taavonTosanBin: {taavonTosanBin}");

                        #region Tosan

                        if (!string.IsNullOrWhiteSpace(mediatorConfiguration.TaavonTosanBin) && inputOtpRequestData.CardInfo.Pan.StartsWith(mediatorConfiguration.TaavonTosanBin))
                        {
                            dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorConfiguration.TosanHarimZone) };

                            logger.MediatorInFlowData("Is inside taavon section");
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
                            var trace = (await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0');

                            var useQueue = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-UseCmsQueue");
                            var validCardNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-ValidCardNumber");

                            var sendByQueue = useQueue.ToLower() switch
                            {
                                "pod" => true,
                                "core" => true,
                                "all" => true,
                                _ => false || (!string.IsNullOrWhiteSpace(validCardNum) && validCardNum.SplitString(",").ToList().Any(x => !string.IsNullOrWhiteSpace(x) && x.Equals(inputOtpRequestData.CardInfo.Pan)))
                            };

                            dispatcherMessage.SetExtraValue("sendByQueue", sendByQueue);
                            if (sendByQueue)
                            {
                                logger.LogInformation($"RequestOtpSendType Queue {inputOtpRequestData.CardInfo.Pan}");
                                var outputRequest = CmsIssuerQueueOutputRequest.Create(inputRequest, inputOtpRequestData, dispatcherMessage.ClientId, trace);
                                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                                requestId: dispatcherMessage.RequestId,
                                connectionName: "CmsGenerateOTP",
                                connectionUriString: CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-CmsConnectionUri"),
                                content: outputRequest.ToSafeJson(),
                                writeQueue: CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-CmsWriteQueue"),
                                readQueue: CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-CmsReadQueue"),
                                isAsync: false,
                                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                                consumerListenerIsActive: true,
                                readWriteMode: QueueRequestReadWrite.TextMessage,
                                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                                username: CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-CmsQueueUsername"),
                                password: CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-CmsQueuePassword")
                                );
                                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>> 
                                { 
                                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "generateOTP") 
                                };
                            }
                            else
                            {
                                var outputRequest = CmsOutputRequest.Set(mediatorConfiguration, inputOtpRequestData, inputRequest, trace);
                                dispatcherMessage.EndPointModel.EndPointUri = outputRequest;
                                dispatcherMessage.EndPointModel.MethodName = string.Empty;
                                dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                            }
                            dispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
                        }

                        #endregion

                        dispatcherMessage.ContentType = "application/json";
                        dispatcherMessage.SetExtraValue("requestItem", inputRequest);
                    }
                }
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
                if (dispatcherMessage.GetExtraValue<MethodType>("MethodType") == MethodType.Tosan)
                {
                    logger.LogInformation($"Response from tosan is: {dispatcherMessage.EndPointResponse}");
                    return;
                }
                else
                {
                    string dataValidUntilTime;
                    string mobileNumber;
                    string inputData;
                    string rsCode;

                    var sendByQueue = dispatcherMessage.GetExtraValue<bool>("sendByQueue");
                    if (sendByQueue)
                    {
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<CmsQueueResponse>();
                        rsCode = response.ServiceRsCodeString;
                        dataValidUntilTime = response.DataValidUntilTimestamp;
                        mobileNumber = response.MobileNumber;
                        inputData = string.Empty;
                        if (response.ServiceRsCode == (int)CMSRsCodeType.Success && response.ServiceRsCodeString == "Success")
                            GenerateSucccessResult(dispatcherMessage, dataValidUntilTime, mobileNumber, rsCode, inputData);
                        else
                        {
                            logger.LogWarning(message: $"CmsQueueResponseUnsuccess,ServiceRsCode:{response.ServiceRsCode}-ServiceRsCodeString:{response.ServiceRsCodeString}");
                            throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
                        }
                    }
                    else
                    {
                        var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.EndPointResponse.ConvertToBytes()));
                        var response = Response.Set(xmlElement);
                        rsCode = response.RsCode;
                        dataValidUntilTime = response.DataValidUntilTimestamp;
                        mobileNumber = response.MobileNumber;
                        inputData = response.InputData;
                        if (rsCode == "Success" && inputData == "General")
                            GenerateSucccessResult(dispatcherMessage, dataValidUntilTime, mobileNumber, rsCode, inputData);
                        else
                        {
                            throw new MediatorException("Invalid card info", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "card not found", ParamName = "pan" } }, new object[] { "Code", "CARD_NOT_FOUND" });
                        }
                    }
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
            }
        }

        private static void GenerateSucccessResult(DispatcherMessage dispatcherMessage, string dataValidUntilTime, string mobileNumber, string rsCode, string inputData)
        {
            if (!string.IsNullOrWhiteSpace(dataValidUntilTime) && dataValidUntilTime.Contains("++"))
            {
                var splitedDate = dataValidUntilTime.Replace("++", "").Split('+');
                splitedDate[1] = splitedDate[1].Replace(":", "");
                dataValidUntilTime = splitedDate[0] + splitedDate[1];
            }
            var result = SuccessResult.Set
                (status: 0,
                description: "Operation successfull",
                trace: dispatcherMessage.GetExtraValue<string>("trace"),
                correlationId: dispatcherMessage.GetExtraValue<string>("correlationId"),
                dataValidUntilTimestamp: dataValidUntilTime,
                type: "TEXT_TO_CARDHOLDER",
                value: mobileNumber.Substring(0, 4) + "*****" + mobileNumber.Substring(mobileNumber.Length - 2, 2)
                );
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
        }

        #region PrivateMethods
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

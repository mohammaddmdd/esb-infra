using Apache.NMS;
using Mediator.Harim.General.Helpers;
using Mediator.Harim.General.Models;
using Mediator.Harim.General.Models.SubModels;
using Mediator.Harim.General.Shares;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System.Globalization;
using System.Xml.Linq;

//ESBEX-4148
namespace Mediator.Harim.General
{
    public class Mediator : IMediator
    {
        private static int requestCount = 0;
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var mediatorOptions = MediatorConfiguration.Set(dispatcherMessage.ApiOptions);

                var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                dispatcherMessage.EndPointModel.MethodName = MediatorConst.ShetabVasHarimRequestOtpMethod;
                var sequenceNumber = await cacheService.GetSequenceNumber();
                if ((inputRequest.CardNumber.StartsWith(mediatorOptions.FirstBin) || inputRequest.CardNumber.StartsWith(mediatorOptions.SecondBin) || (mediatorOptions.EdqamBins != null && mediatorOptions.EdqamBins.Any(x => inputRequest.CardNumber.StartsWith(x)))) && (string.IsNullOrWhiteSpace(mediatorOptions.TaavonTosanBin) || !inputRequest.CardNumber.StartsWith(mediatorOptions.TaavonTosanBin)))
                {
                    if (inputRequest.GetOtpType == null)
                        inputRequest.GetOtpType = inputRequest.SendSMS ? (int)GetOtpType.SMS : (int)GetOtpType.Notif;

                    var useQueue = CommonHelper.GetConfig(dispatcherMessage, "Ex-Harim-General-UseCmsQueue");
                    var validCardNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-Harim-General-ValidCardNumber");

                    var isPod = mediatorOptions.BankName.Equals("Pasargad", StringComparison.OrdinalIgnoreCase) && mediatorOptions.PodProducts.Contains(inputRequest.CardNumber.Substring(6, 2));
                    if (isPod)
                        mediatorOptions.CmsUrl = mediatorOptions.PodCmsUrl;

                    var sendByQueue = useQueue.ToLower() switch
                    {
                        "pod" when isPod => true,
                        "core" when !isPod => true,
                        "all" => true,
                        "true" => true,
                        _ => false || (!string.IsNullOrWhiteSpace(validCardNum) && validCardNum.SplitString(",").ToList().Any(x => !string.IsNullOrWhiteSpace(x) && x.Equals(inputRequest.CardNumber)))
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
                        logger.LogInformation($"RequestOtpSendType Queue {inputRequest.CardNumber} - isPod: {isPod}");
                        logger.LogInformation($"QueueConfig ConnectionName: {queueConfig.ConnectionName} - WriteQueue: {queueConfig.WriteQueue} - ReadQueue: {queueConfig.ReadQueue}.");
                        var outputRequest = CmsOutputRequest.Create(inputRequest, mediatorOptions, dispatcherMessage.ClientId, client?.Name, sequenceNumber);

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
                        dispatcherMessage.EndPointModel.EndPointUri = $"{mediatorOptions.CmsUrl}?serviceName=generateOTP&userName={mediatorOptions.CMSHttpUsername}&password={mediatorOptions.CMSHttpPassword}&cardPAN={inputRequest.CardNumber}&trace={sequenceNumber.ToString().PadLeft(8, '0')}&amount={inputRequest.Amount}&sendSMS={inputRequest.SendSMS}";
                        dispatcherMessage.EndPointModel.MethodName = string.Empty;
                        dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                        dispatcherMessage.HttpMethod = HttpMethodType.Get;
                    }
                    dispatcherMessage.SetExtraValue(MediatorConst.MethodType, MethodType.Issuary);
                }
                else if (!string.IsNullOrWhiteSpace(mediatorOptions.TaavonTosanBin) && inputRequest.CardNumber.StartsWith(mediatorOptions.TaavonTosanBin) && mediatorOptions.TaavonTosanBin.StartsWith(mediatorOptions.FirstBin))
                {
                    logger.MediatorInFlowData("IsSendingToTosan");
                    await GenerateTaavonTosanRequest(dispatcherMessage, requestManager, logger, inputRequest, mediatorOptions, client, sequenceNumber);
                }
                else
                    await GenerateAcquiryRequest(dispatcherMessage, requestManager, logger, inputRequest, mediatorOptions, client, sequenceNumber);
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me.Message);
                var message = await requestManager.GetResultMessageByRsCode(me.RsCode);
                var result = MainResult.CreateUnsuccess(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                var result = MainResult.CreateUnsuccess(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endpoint = dispatcherMessage.EndPointResponse.ToSafeString();
                Message message;

                if (string.IsNullOrWhiteSpace(endpoint))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    var result = MainResult.CreateUnsuccess(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    return;
                }

                var methodType = dispatcherMessage.GetExtraValue<MethodType>(MediatorConst.MethodType);
                logger.MediatorOutFlowData($"{MediatorConst.MethodType}: {methodType}");

                if (methodType == MethodType.Acquiry || methodType == MethodType.Tosan)
                {
                    var harimResponse = endpoint.JsonDeserializeUnsafe<HarimResponse>();
                    var rsCode = harimResponse.Status.ToSafeInt() == 0 ? 1 : 0;
                    message = await requestManager.GetResultMessageByRsCode(rsCode);
                    var result = AcquiryTosanResult.Create(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    var sendByQueue = dispatcherMessage.GetExtraValue<bool>("sendByQueue");
                    logger.MediatorOutFlowData($"RequestOtp sendByQueue:{sendByQueue}");
                    if (sendByQueue)
                    {
                        var response = endpoint.JsonDeserialize<CmsQueueResponse>();
                        var result = await CreateResultFromCmsQueueResponse(requestManager, response);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    else
                    {
                        var xmlElementResponse = XElement.Load(new MemoryStream(endpoint.ConvertToBytes()));
                        var xmlResponse = XmlResponse.Create(xmlElementResponse);
                        var result = await CreateResultFromCmsResponse(requestManager, xmlResponse);
                        dispatcherMessage.EndPointResponse = result;
                    }
                }
                logger.MediatorOutFlowData("HarimGeneralFinished.");
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me.Message);
                var message = await requestManager.GetResultMessageByRsCode(me.RsCode);
                var result = MainResult.CreateUnsuccess(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                var result = MainResult.CreateUnsuccess(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
        }


        #region PRIVATE METHODS

        private async Task GenerateTaavonTosanRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, InputRequest inputRequest, MediatorConfiguration mediatorOptions, ClientModel client, long sequenceNumber)
        {
            dispatcherMessage.EndPointModel.EndPointUri = mediatorOptions.TosanHarimUrl;
            dispatcherMessage.EndPointModel.MethodName = MediatorConst.TaavonTosanRequestOtpMethod;

            var otpRequest = OtpRequest.Create(inputRequest);
            var otpRequestToEncrypt = otpRequest.ToSafeJson().ConvertToBytes();

            EncOtpRequestData encryptedCardInfo;

            if (mediatorOptions.UseHarimEncryptionByPem)
                encryptedCardInfo = EncryptionHelper.EncryptAes(otpRequestToEncrypt, mediatorOptions.HarimTosanPublicPem, logger);
            else
                encryptedCardInfo = await requestManager.Encrypt(otpRequestToEncrypt, mediatorOptions.HarimTosanPublic);

            var tosanOutputRequest = TosanOutputRequest.Create(inputRequest, mediatorOptions, encryptedCardInfo, sequenceNumber, client.Id, client?.Name);

            dispatcherMessage.SecondaryBodyBytes = tosanOutputRequest.ToSafeJson().ConvertToBytes();
            var authorizationHeader = GenerateBasicAuth(mediatorOptions.TosanSharedSecret, mediatorOptions.TosanHarimUserName);
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]> { { MediatorConst.Host, new[] { mediatorOptions.TosanHostName } } };
            requestManager.SetHarimSignature(dispatcherMessage, mediatorOptions.HarimTosanPrivate, null, new[] { MediatorConst.ClientIp, MediatorConst.AcceptVersion });
            dispatcherMessage.RequestHeaders.Add(MediatorConst.Authorization, new[] { authorizationHeader });
            dispatcherMessage.RequestHeaders.Add(MediatorConst.Accept, new[] { MediatorConst.JsonContentType });
            var requestHeaders = dispatcherMessage.RequestHeaders.Select(a => new { a.Key, a.Value }).ToSafeJson();
            logger.MediatorInFlowData($"SendingDetailToTosan:Headers:{requestHeaders}");

            dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorOptions.TosanHarimZone) };

            dispatcherMessage.SetExtraValue(MediatorConst.MethodType, MethodType.Tosan);
        }

        private async Task GenerateAcquiryRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, InputRequest inputRequest, MediatorConfiguration mediatorOptions, ClientModel client, long sequenceNumber)
        {
            dispatcherMessage.EndPointModel.MethodName = "/shetabvas-harim/rest/v1/harim/requestOtp";
            var cardInfo = CardInfo.Create(inputRequest);
            var cardInfoToEncrypt = cardInfo.ToSafeJson().ConvertToBytes();
            EncOtpRequestData encryptedCardInfo;

            if (mediatorOptions.UseHarimEncryptionByPem)
                encryptedCardInfo = EncryptionHelper.EncryptAes(cardInfoToEncrypt, mediatorOptions.HarimAcquiryPublicKeyPem, logger);
            else
                encryptedCardInfo = await requestManager.Encrypt(cardInfoToEncrypt, mediatorOptions.HarimAcquiryPublicKey);

            var acquiryOutputRequest = AcquiryOutputRequest.Create(inputRequest, mediatorOptions, encryptedCardInfo, sequenceNumber, dispatcherMessage.ClientId, client?.Name);
            var acquiryOutputRequestJson = acquiryOutputRequest.ToSafeJson();


            dispatcherMessage.RequestHeaders.Add(MediatorConst.Host, new[] { mediatorOptions.HostName });

            dispatcherMessage.SecondaryBodyBytes = acquiryOutputRequestJson.ConvertToBytes();
            requestManager.SetHarimSignature(dispatcherMessage, mediatorOptions.HarimAcquiryPrivateKey, null, new[] { MediatorConst.ClientIp });

            var authorizationHeader = GenerateBasicAuth(mediatorOptions.HarimSharedSecret, mediatorOptions.HarimUserName);
            dispatcherMessage.RequestHeaders.Add(MediatorConst.Authorization, new[] { authorizationHeader });
            dispatcherMessage.RequestHeaders.Add(MediatorConst.Accept, new[] { MediatorConst.JsonContentType });

            dispatcherMessage.SetExtraValue(MediatorConst.MethodType, MethodType.Acquiry);

            var harimUrl = mediatorOptions.HarimUrl;

            dispatcherMessage.EndPointModel.EndPointUri = harimUrl;
            dispatcherMessage.EndPointModel.MethodName = string.Empty;
            dispatcherMessage.EndPointThumbPrints[dispatcherMessage.MediatorIndex] = mediatorOptions.HarimNetCertificateThumbprint;
            dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorOptions.HarimZone) };

            if (!string.IsNullOrEmpty(mediatorOptions.HarimNetCertificateThumbprint))
                dispatcherMessage.EndPointIncludeCerts[dispatcherMessage.MediatorIndex] = true;

            if (!string.IsNullOrWhiteSpace(mediatorOptions.HarimEndPointId))
                dispatcherMessage.EndPointIds[dispatcherMessage.MediatorIndex] = mediatorOptions.HarimEndPointId;

            var securityApp = SecurityApp.Create(acquiryOutputRequestJson, harimUrl);
            logger.MediatorInFlowData("SecurityAppInput:" + securityApp.ToSafeJson());
        }

        public static string GenerateBasicAuth(string sharedSecret, string harimUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);

            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((harimUserName + ":" + password).ConvertToBytes())}";
            return authorization;
        }

        private async Task<string> CreateResultFromCmsResponse(IRequestManager requestManager, XmlResponse xmlResponse)
        {
            Message message;
            if (xmlResponse.InputData == MediatorConst.General && xmlResponse.RsCode == MediatorConst.Success)
            {
                var mobileNumber = xmlResponse.MobileNumber.Substring(0, 4) + "*****" + xmlResponse.MobileNumber.Substring(xmlResponse.MobileNumber.Length - 2, 2);
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var otp = !string.IsNullOrWhiteSpace(xmlResponse.Code) ? xmlResponse.Code : string.Empty;
                var result = Result.Create(message, mobileNumber, xmlResponse.DataValidUntilTimestamp, otp);
                return result.ToSafeJson();
            }
            else
            {
                if (xmlResponse.RsCode == MediatorConst.BusinessException && (xmlResponse.InputData == MediatorConst.General || xmlResponse.InputData == MediatorConst.CardPAN))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    message.FaMessage = xmlResponse.Message;
                }
                else if (xmlResponse.InputData == MediatorConst.MobileNumberInput && xmlResponse.RsCode == MediatorConst.MobileNotConfirmed)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.MobileNumberIsNotConfirmed);
                else if (xmlResponse.InputData == MediatorConst.PinValidationType && xmlResponse.RsCode == MediatorConst.BusinessException)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.PinValidationTypeIsStatic);
                else if (xmlResponse.InputData == MediatorConst.Pin2State && xmlResponse.RsCode == MediatorConst.BusinessException)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotApproval);
                    message.FaMessage = xmlResponse.Message;
                }
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotApproval);

                var result = MainResult.CreateUnsuccess(message);
                return result.ToSafeJson();
            }
        }
        private async Task<IResult> CreateResultFromCmsQueueResponse(IRequestManager requestManager, CmsQueueResponse response)
        {
            Message message;

            IResult result;
            if (response.ServiceRsCode == (int)CMSRsCodeType.Success && response.ServiceRsCodeString == MediatorConst.Success)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var mobile = response.MobileNumber.Substring(0, 4) + "*****" + response.MobileNumber.Substring(response.MobileNumber.Length - 2, 2);
                var otp = !string.IsNullOrEmpty(response.Code) ? response.Code : string.Empty;
                result = Result.Create(message, mobile, response.DataValidUntilTimestamp, otp);
            }
            else
            {
                var rsCode = 7;
                if (response.ServiceRsCode == (int)CMSRsCodeType.BusinessException && response.ServiceRsCodeString == MediatorConst.BusinessException)
                    rsCode = 4115;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPrCode && response.ServiceRsCodeString == MediatorConst.InvalidPrCode)
                    rsCode = 2114;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidCardPAN && response.ServiceRsCodeString == MediatorConst.InvalidCardPAN)
                    rsCode = 4112;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.CardHolderNotFound && response.ServiceRsCodeString == MediatorConst.CardHolderNotFound)
                    rsCode = 4785;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.CardNotFound && response.ServiceRsCodeString == MediatorConst.CardNotFound)
                    rsCode = 4123;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidCardState && response.ServiceRsCodeString == MediatorConst.InvalidCardState)
                    rsCode = 3084;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidGetOtpType && response.ServiceRsCodeString == MediatorConst.InvalidGetOtpType)
                    rsCode = 3997;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidJson && response.ServiceRsCodeString == MediatorConst.InvalidJson)
                    rsCode = 4786;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidMobileNumber && response.ServiceRsCodeString == MediatorConst.InvalidMobileNumber)
                    rsCode = 1980;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPin1ValidationTypeFixedPin && response.ServiceRsCodeString == MediatorConst.InvalidPin1ValidationTypeFixedPin)
                    rsCode = 4787;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPin2ValidationTypeFixedPin && response.ServiceRsCodeString == MediatorConst.InvalidPin2ValidationTypeFixedPin)
                    rsCode = 1671;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPINType && response.ServiceRsCodeString == MediatorConst.InvalidPINType)
                    rsCode = 4774;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.OTPAlreadyGeneratedIsValid && response.ServiceRsCodeString == MediatorConst.OTPAlreadyGeneratedIsValid)
                    rsCode = 4530;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.Pin1StateIsNotEnabled && response.ServiceRsCodeString == MediatorConst.Pin1StateIsNotEnabled)
                    rsCode = 4788;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.Pin2StateIsNotEnabled && response.ServiceRsCodeString == MediatorConst.Pin2StateIsNotEnabled)
                    rsCode = 4789;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.UnconfirmedCustomerMobileNumber && response.ServiceRsCodeString == MediatorConst.UnconfirmedCustomerMobileNumber)
                    rsCode = 4790;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.UnsupportedService && response.ServiceRsCodeString == MediatorConst.UnsupportedService)
                    rsCode = 4791;

                message = await requestManager.GetResultMessageByRsCode(rsCode);
                result = MainResult.CreateUnsuccess(message);
            }
            return result;
        }
        #endregion
    }
}

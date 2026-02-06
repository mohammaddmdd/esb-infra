using System;
using System.IO;
using Apache.NMS;
using System.Linq;
using System.Xml.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Harim.General.v2.Models;
using Mediator.Harim.General.v2.Shares;
using Mediator.Harim.General.v2.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Harim.General.v2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Harim.General.v2.Helpers.HeaderHelper;

namespace Mediator.Harim.General.v2
{
    public class Mediator : IMediator
    {
        private static int requestCount = 0;
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{GenerateOtpConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var mediatorConfiguration = MediatorConfiguration.Create(dispatcherMessage.ApiOptions);
                dispatcherMessage.EndPointModel.MethodName = GenerateOtpConst.MethodName;

                var harimAcquire = mediatorConfiguration.HarimAcquire;
                if (!string.IsNullOrWhiteSpace(inputRequest.Acquire))
                    harimAcquire = inputRequest.Acquire;
                if (!string.IsNullOrWhiteSpace(inputRequest.CardAcceptorTel))
                    mediatorConfiguration.CardAcceptorTel = inputRequest.CardAcceptorTel;

                #region Issuer

                if ((inputRequest.CardNumber.StartsWith(mediatorConfiguration.FirstBin)
                    || inputRequest.CardNumber.StartsWith(mediatorConfiguration.SecondBin)
                    || (mediatorConfiguration.EdqamBins != null && mediatorConfiguration.EdqamBins.Any(x => inputRequest.CardNumber.StartsWith(x))))
                    && (string.IsNullOrWhiteSpace(mediatorConfiguration.TaavonTosanBin)
                    || !inputRequest.CardNumber.StartsWith(mediatorConfiguration.TaavonTosanBin)))
                    await GenerateIssuaryRequest(dispatcherMessage, requestManager, cacheService, logger, inputRequest, mediatorConfiguration, harimAcquire);

                #endregion

                #region Tosan

                else if (!string.IsNullOrWhiteSpace(mediatorConfiguration.TaavonTosanBin) && inputRequest.CardNumber.StartsWith(mediatorConfiguration.TaavonTosanBin) && mediatorConfiguration.TaavonTosanBin.StartsWith(mediatorConfiguration.FirstBin))
                {
                    logger.MediatorInFlowData("TosanSection");

                    dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorConfiguration.TosanHarimZone) };
                    dispatcherMessage.EndPointModel.EndPointUri = mediatorConfiguration.TosanHarimUrl;
                    dispatcherMessage.EndPointModel.MethodName = GenerateOtpConst.RequestOtpV1MethodName;

                    var taavonTosanCardData = TaavonTosanCard.Create(inputRequest);

                    var encryptedCardInfo = mediatorConfiguration.UseHarimEncryptionByPem
                    ? EncryptionHelper.EncryptAes(taavonTosanCardData.ToSafeJson().ConvertToBytes(), mediatorConfiguration.HarimTosanPublicPem, logger)
                    : await requestManager.Encrypt(taavonTosanCardData.ToSafeJson().ConvertToBytes(), mediatorConfiguration.HarimTosanPublic);

                    var sequenceNumber = await cacheService.GetSequenceNumber();
                    var taavonData = TaavonSendData.Create(dispatcherMessage, sequenceNumber, encryptedCardInfo, inputRequest, harimAcquire, mediatorConfiguration.HarimMcc, mediatorConfiguration.CardAcceptorTel);

                    dispatcherMessage.SecondaryBodyBytes = taavonData.ToSafeJson().ConvertToBytes();

                    var authorizationHeader = HeaderHelper.GetBasicAuth(mediatorConfiguration.TosanSharedSecret, mediatorConfiguration.TosanHarimUserName);
                    dispatcherMessage.RequestHeaders = new Dictionary<string, string[]> { { GenerateOtpConst.Host, new[] { mediatorConfiguration.TosanHostName } } };

                    var exceptionHeaders = new[] { GenerateOtpConst.ClientIp, GenerateOtpConst.AcceptVersion };
                    requestManager.SetHarimSignature(dispatcherMessage, mediatorConfiguration.HarimTosanPrivate, null, exceptionHeaders);

                    GenerateHeaders(dispatcherMessage, authorizationHeader);

                    logger.MediatorInFlowData($"Sending detail to Tosan: Headers: {dispatcherMessage.RequestHeaders.Select(a => new { a.Key, a.Value }).ToSafeJson()}");

                    dispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Tosan);
                }

                #endregion

                #region Acquirer

                else
                {
                    var acquirerSendData = await CreateAcquirerSendData(dispatcherMessage, requestManager, cacheService, inputRequest, mediatorConfiguration, harimAcquire, logger);
                    var authorizationHeader = HeaderHelper.GetBasicAuth(mediatorConfiguration.SharedSecret, mediatorConfiguration.HarimUserName);

                    dispatcherMessage.RequestHeaders.Add(GenerateOtpConst.Host, new[] { mediatorConfiguration.HostName });
                    dispatcherMessage.SecondaryBodyBytes = acquirerSendData.ToSafeJson().ConvertToBytes();

                    requestManager.SetHarimSignature(dispatcherMessage, mediatorConfiguration.HarimPrivateKey, null, new[] { GenerateOtpConst.ClientIp, GenerateOtpConst.AcceptVersionSign, GenerateOtpConst.Signature });
                    GenerateHeaders(dispatcherMessage, authorizationHeader);

                    dispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Acquiry);
                    dispatcherMessage.EndPointModel.EndPointUri = mediatorConfiguration.HarimUrlV2;
                    dispatcherMessage.EndPointModel.MethodName = string.Empty;
                    dispatcherMessage.RequestZones = new List<QueueExecutorZone> { QueueExecutorZoneManager.Deserialize(mediatorConfiguration.HarimZone) };

                    dispatcherMessage.EndPointThumbPrints[dispatcherMessage.MediatorIndex] = mediatorConfiguration.HarimNetCertificateThumbprint;
                    if (!string.IsNullOrEmpty(mediatorConfiguration.HarimNetCertificateThumbprint))
                        dispatcherMessage.EndPointIncludeCerts[dispatcherMessage.MediatorIndex] = true;

                    if (!string.IsNullOrWhiteSpace(mediatorConfiguration.HarimEndPointId))
                        dispatcherMessage.EndPointIds[dispatcherMessage.MediatorIndex] = mediatorConfiguration.HarimEndPointId;


                    var securityAppInput = SecurityAppInput.Create(acquirerSendData.ToSafeJson(), mediatorConfiguration.HarimUrlV2);
                    logger.MediatorInFlowData("SecurityAppInput: " + securityAppInput.ToSafeJson());
                }

                #endregion
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me.Message);
                await GenerateUnsuccessEndPoint(dispatcherMessage, requestManager, me.RsCode);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await GenerateUnsuccessEndPoint(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError);
            }

            dispatcherMessage.ContentType = GenerateOtpConst.JsonContentType;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var methodType = dispatcherMessage.GetExtraValue<MethodType>(GenerateOtpConst.MethodType);
                logger.MediatorOutFlowData($"{GenerateOtpConst.MethodType}: {methodType}");

                var endpoint = dispatcherMessage.EndPointResponse.ToSafeString();
                if (string.IsNullOrWhiteSpace(endpoint))
                    await GenerateUnsuccessEndPoint(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError);
                else
                {

                    if (methodType == MethodType.Acquiry || methodType == MethodType.Tosan)
                    {
                        var harimResponse = endpoint.JsonDeserializeUnsafe<HarimResponse>();
                        var rsCode = harimResponse.status == "0"
                            ? (int)RsCodeType.SuccessResult
                            : (int)RsCodeType.UnknownError;
                        var message = await requestManager.GetResultMessageByRsCode(rsCode);
                        var result = AcquiryResult.Create(message);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    else
                    {
                        var sendByQueue = dispatcherMessage.GetExtraValue<bool>("sendByQueue");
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
                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        }
                    }                    
                }

                dispatcherMessage.SetExtraValue($"{GenerateOtpConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = GenerateOtpConst.JsonContentType;
                logger.MediatorOutFlowData("HarimGeneral finished.");
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                await GenerateUnsuccessEndPoint(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        public async Task GenerateUnsuccessEndPoint(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var result = UnsuccessResult.Create(message);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
        }

        private async Task GenerateIssuaryRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService, ILogger logger, InputRequest inputRequest, MediatorConfiguration mediatorConfiguration, string harimAcquire)
        {
            logger.LogInformation($"GenerateIssuaryRequest");

            // IsPod
            var isPod = mediatorConfiguration.BankName == GenerateOtpConst.Pasargad && mediatorConfiguration.PodProducts.Contains(inputRequest.CardNumber.Substring(6, 2));
            if (isPod)
                mediatorConfiguration.CmsUrl = mediatorConfiguration.PodCmsUrl;

            // Default Req Send Sms Or Get pass In Output 
            if (inputRequest.GetOtpType == null)
                inputRequest.GetOtpType = inputRequest.SendSMS ? (int)GetOtpType.SMS : (int)GetOtpType.Notif;

            // Is Valid ApiKey To Get Pass In Output
            List<string> harimOutputValidApiKeys = null;
            if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConfigConst.HarimOutputValidApiKeys, out var harimOutputValidApi))
                harimOutputValidApiKeys = harimOutputValidApi?.Trim()?.ToLower()?.SplitString(",").ToList();

            var hasNotification = dispatcherMessage.GetExtraValue<bool>(GenerateOtpConst.HasNotification);

            if (!hasNotification && inputRequest.GetOtpType == (int)GetOtpType.Notif && harimOutputValidApiKeys != null && harimOutputValidApiKeys.Any() && !harimOutputValidApiKeys.Any(a => a == dispatcherMessage.ApiKey.ToLower()))
                await GenerateUnsuccessEndPoint(dispatcherMessage, requestManager, (int)RsCodeType.NotPermissionToThisRequest);

            var sequenceNumber = await cacheService.GetSequenceNumber();

            var useQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.HarimGeneralV2UseCmsQueue);
            var validCardNum = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.HarimGeneralV2ValidCardNumber);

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
                var outputRequest = CmsOutputRequest.Create(inputRequest, dispatcherMessage.ClientId, sequenceNumber, harimAcquire);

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
                var endPointUri = OutputRequest.Create(inputRequest, mediatorConfiguration, dispatcherMessage.ClientId, sequenceNumber, harimAcquire);
                dispatcherMessage.EndPointModel.EndPointUri = endPointUri;
                dispatcherMessage.EndPointModel.MethodName = string.Empty;
                dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                logger.LogInformation($"RequestOtpSendType Http {inputRequest.CardNumber}");
            }
            dispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Issuary);
        }

        private static void GenerateHeaders(DispatcherMessage dispatcherMessage, string authorizationHeader)
        {
            var headers = new Dictionary<string, string> {
                        { GenerateOtpConst.Authorization,authorizationHeader} ,
                        { GenerateOtpConst.Accept,GenerateOtpConst.JsonContentType} ,
                    };
            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private async Task<BankSendData> CreateAcquirerSendData(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService, InputRequest inputRequest, MediatorConfiguration mediatorConfiguration, string harimAcquire, ILogger logger)
        {
            var cardData = CardData.Create(inputRequest);

            EncOtpRequestData encryptedCardInfo;
            if (mediatorConfiguration.UseHarimEncryptionByPem)
                encryptedCardInfo = EncryptionHelper.EncryptAes(cardData.ToSafeJson().ConvertToBytes(), mediatorConfiguration.HarimPublicPem, logger);
            else
                encryptedCardInfo = await requestManager.Encrypt(cardData.ToSafeJson().ConvertToBytes(), mediatorConfiguration.HarimPublic);

            var seqNumber = await cacheService.GetSequenceNumber();
            var bankSendData = BankSendData.Create(encryptedCardInfo, inputRequest, dispatcherMessage.ClientId, mediatorConfiguration, seqNumber, harimAcquire);

            return bankSendData;
        }

        private async Task<IResult> CreateResultFromCmsResponse(IRequestManager requestManager, XmlResponse xmlResponse)
        {
            Message message;
            IResult result;
            if (xmlResponse.InputData == GenerateOtpConst.General && xmlResponse.RsCode == GenerateOtpConst.Success)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var mobile = xmlResponse.MobileNumber.Substring(0, 4) + "*****" + xmlResponse.MobileNumber.Substring(xmlResponse.MobileNumber.Length - 2, 2);
                var otp = !string.IsNullOrEmpty(xmlResponse.Code) ? xmlResponse.Code : string.Empty;
                result = Result.Create(message, mobile, xmlResponse.DataValidUntilTimestamp, otp);
            }
            else
            {
                if (xmlResponse.InputData == GenerateOtpConst.MobileNumber && xmlResponse.RsCode == GenerateOtpConst.MobileNotConfirmed)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.MobileNumberIsNotConfirmed);

                else if (xmlResponse.RsCode == GenerateOtpConst.BusinessException && (xmlResponse.InputData == GenerateOtpConst.General || xmlResponse.InputData == GenerateOtpConst.CardPAN))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    message.FaMessage = xmlResponse.Message;
                }

                else if (xmlResponse.InputData == GenerateOtpConst.PinValidationType && xmlResponse.RsCode == GenerateOtpConst.BusinessException)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.PinValidationTypeIsStatic);

                else if (xmlResponse.InputData == GenerateOtpConst.GetOTPType && xmlResponse.RsCode == GenerateOtpConst.InvalidInputData)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WayGetPasswordIncorrect);

                else if (xmlResponse.InputData == GenerateOtpConst.OTP && xmlResponse.RsCode == GenerateOtpConst.BusinessException)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.DynamicPasswordStillValid);
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotApproval);

                result = UnsuccessResult.Create(message);
            }
            return result;
        }
        private static async Task<MainResult> CreateResultFromCmsQueueResponse(IRequestManager requestManager, CmsQueueResponse response)
        {
            Message message;
            MainResult result;
            if (response.ServiceRsCode == (int)CMSRsCodeType.Success && response.ServiceRsCodeString == GenerateOtpConst.Success)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var mobile = response.MobileNumber.Substring(0, 4) + "*****" + response.MobileNumber.Substring(response.MobileNumber.Length - 2, 2);
                var otp = !string.IsNullOrEmpty(response.Code) ? response.Code : string.Empty;
                result = Result.Create(message, mobile, response.DataValidUntilTimestamp, otp);
            }
            else
            {
                var rsCode = 7;
                if (response.ServiceRsCode == (int)CMSRsCodeType.BusinessException && response.ServiceRsCodeString == GenerateOtpConst.BusinessException)
                    rsCode = 4115;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPrCode && response.ServiceRsCodeString == GenerateOtpConst.InvalidPrCode)
                    rsCode = 2114;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidCardPAN && response.ServiceRsCodeString == GenerateOtpConst.InvalidCardPAN)
                    rsCode = 4112;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.CardHolderNotFound && response.ServiceRsCodeString == GenerateOtpConst.CardHolderNotFound)
                    rsCode = 4785;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.CardNotFound && response.ServiceRsCodeString == GenerateOtpConst.CardNotFound)
                    rsCode = 4123;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidCardState && response.ServiceRsCodeString == GenerateOtpConst.InvalidCardState)
                    rsCode = 3084;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidGetOtpType && response.ServiceRsCodeString == GenerateOtpConst.InvalidGetOtpType)
                    rsCode = 3997;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidJson && response.ServiceRsCodeString == GenerateOtpConst.InvalidJson)
                    rsCode = 4786;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidMobileNumber && response.ServiceRsCodeString == GenerateOtpConst.InvalidMobileNumber)
                    rsCode = 1980;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPin1ValidationTypeFixedPin && response.ServiceRsCodeString == GenerateOtpConst.InvalidPin1ValidationTypeFixedPin)
                    rsCode = 4787;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPin2ValidationTypeFixedPin && response.ServiceRsCodeString == GenerateOtpConst.InvalidPin2ValidationTypeFixedPin)
                    rsCode = 1671;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.InvalidPINType && response.ServiceRsCodeString == GenerateOtpConst.InvalidPINType)
                    rsCode = 4774;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.OTPAlreadyGeneratedIsValid && response.ServiceRsCodeString == GenerateOtpConst.OTPAlreadyGeneratedIsValid)
                    rsCode = 4530;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.Pin1StateIsNotEnabled && response.ServiceRsCodeString == GenerateOtpConst.Pin1StateIsNotEnabled)
                    rsCode = 4788;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.Pin2StateIsNotEnabled && response.ServiceRsCodeString == GenerateOtpConst.Pin2StateIsNotEnabled)
                    rsCode = 4789;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.UnconfirmedCustomerMobileNumber && response.ServiceRsCodeString == GenerateOtpConst.UnconfirmedCustomerMobileNumber)
                    rsCode = 4790;
                else if (response.ServiceRsCode == (int)CMSRsCodeType.UnsupportedService && response.ServiceRsCodeString == GenerateOtpConst.UnsupportedService)
                    rsCode = 4791;

                message = await requestManager.GetResultMessageByRsCode(rsCode);
                result = UnsuccessResult.Create(message);
            }
            return result;
        }
        #endregion
    }
}
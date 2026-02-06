using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.NewGenHarim.Issuer.v2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.NewGenHarim.Issuer.v2.Helpers;
using Mediator.NewGenHarim.Issuer.v2.Models;
using Mediator.NewGenHarim.Issuer.v2.Shares;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;
using Apache.NMS;
using System.Net;

namespace Mediator.NewGenHarim.Issuer.v2
{
    public class Mediator : IMediator
    {
        private static long requestCount = 0;
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserializeUnsafe<InputRequest>();
                var mediatorConfiguration = MediatorConfiguration.Create(dispatcherMessage.ApiOptions);
                dispatcherMessage.SetExtraValue("CardNumber", inputRequest.OtpRequestData.CardInfo.Pan);

                #region Issuer

                var isPod = mediatorConfiguration.BankName == "Pasargad" && mediatorConfiguration.PodProductList.Contains(inputRequest.OtpRequestData.CardInfo.Pan.Substring(6, 2));
                if (isPod)
                    mediatorConfiguration.CmsUrl = mediatorConfiguration.PodCmsUrl;

                var useQueue = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-UseCmsQueue");
                var validCardNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-HarimIssuer-ValidCardNumber");

                var sendByQueue = useQueue.ToLower() switch
                {
                    "pod" when isPod => true,
                    "core" when !isPod => true,
                    "all" => true,
                    "true" => true,
                    _ => !string.IsNullOrWhiteSpace(validCardNum) && validCardNum.SplitString(",").ToList().Any(x => !string.IsNullOrWhiteSpace(x) && x.Equals(inputRequest.OtpRequestData.CardInfo.Pan))
                };

                var percentage = CommonHelper.GetConfig(dispatcherMessage, "Ex-Harim-RequestPercentage");
                if (sendByQueue && !string.IsNullOrEmpty(percentage))
                {
                    Interlocked.Increment(ref requestCount);
                    sendByQueue = requestCount % percentage.ToSafeLong() == 0;
                }

                dispatcherMessage.SetExtraValue("sendByQueue", sendByQueue);
                logger.LogInformation($"RequestOtpSendType sendByQueue: {sendByQueue} - isPod: {isPod} - useQueue: {useQueue} - percentage: {percentage} - reqCount: {requestCount}");

                if (sendByQueue)
                {
                    var queueConfig = isPod ? QueueConfig.CreatePod(dispatcherMessage) : QueueConfig.Create(dispatcherMessage);
                    logger.LogInformation($"QueueConfig ConnectionName: {queueConfig.ConnectionName} - WriteQueue: {queueConfig.WriteQueue} - ReadQueue: {queueConfig.ReadQueue}.");
                    var outputRequest = CmsIssuerQueueOutputRequest.Create(inputRequest);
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
                    var outputRequest = CmsOutputRequest.Set(inputRequest, mediatorConfiguration);
                    dispatcherMessage.EndPointModel.EndPointUri = outputRequest;
                }

                dispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
                dispatcherMessage.EndPointModel.MethodName = string.Empty;
                dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                #endregion

                dispatcherMessage.SetExtraValue("requestItem", inputRequest);
                dispatcherMessage.ContentType = "application/json";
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
                var sendByQueue = dispatcherMessage.GetExtraValue<bool>("sendByQueue");
                var cardNum = dispatcherMessage.GetExtraValue<string>("CardNumber");
                var mobileNumber = string.Empty;
                var dataValidUntilTimestamp = string.Empty;
                var msg = string.Empty;
                
                if (sendByQueue)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<CmsQueueResponse>();
                    if (response.ServiceRsCode == (int)CMSRsCodeType.Success && response.ServiceRsCodeString == "Success")
                    {
                        if (!string.IsNullOrWhiteSpace(response.DataValidUntilTimestamp) && response.DataValidUntilTimestamp.Contains("++"))
                        {
                            var splitedDate = response.DataValidUntilTimestamp.Replace("++", "").Split('+');
                            splitedDate[1] = splitedDate[1].Replace(":", "");
                            response.DataValidUntilTimestamp = splitedDate[0] + splitedDate[1];
                        }
                        dataValidUntilTimestamp = response.DataValidUntilTimestamp;
                        mobileNumber = response.MobileNumber;
                        msg = $" - {response.Message}";
                    }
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
                        dataValidUntilTimestamp = response.DataValidUntilTimestamp;
                        mobileNumber = response.MobileNumber;
                    }
                }

                if (!string.IsNullOrEmpty(mobileNumber))
                {
                    var redisKey = $@"Otp:{cardNum}";

                    var hasCacheEnable = dispatcherMessage.ApiOptions.TryGetValue("Ex-Otp-CacheEnable", out var isCacheEnable);
                    if (hasCacheEnable && isCacheEnable.ToSafeBool())
                    {
                        dispatcherMessage.ApiOptions.TryGetValue("Ex-Otp-ResExpireHoursTime", out var resExpireHoursTime);
                        await requestManager.SetRequestCache(new EsbCacheItemModel
                        {
                            CacheKey = redisKey,
                            ExpireTime = TimeSpan.FromHours(resExpireHoursTime.ToSafeInt()),
                            RequestId = dispatcherMessage.RequestId,
                            EsbCacheItem = new EsbCacheItem
                            {
                                Response = mobileNumber,
                                CacheDateTime = DateTime.Now,
                                Content_Type = "application/json",
                                StatusCode = HttpStatusCode.OK
                            }
                        }, dispatcherMessage, true);
                    }
                    dispatcherMessage.EndPointResponse = Result.Create(await requestManager.GetResultMessageByRsCode(1), mobileNumber, dataValidUntilTimestamp, cardNum).ToSafeJson();
                }
                else
                    throw new MediatorException($"InvalidOtpRes{msg}", 0);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

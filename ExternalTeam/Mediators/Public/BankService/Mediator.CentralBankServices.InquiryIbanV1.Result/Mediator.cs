using ResultOutput = Mediator.CentralBankServices.InquiryIbanV1.Result.Models.Result;
using Mediator.CentralBankServices.InquiryIbanV1.Result.Models;
using Mediator.CentralBankServices.InquiryIbanV1.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Linq;
using System.Net;
using System;

//ESBEX-2696
namespace Mediator.CentralBankServices.InquiryIbanV1.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var refrenceNumber = dispatcherMessage.GetExtraValue<string>("Ex-GetIbanInquiryV1-ReferenceNumber");
                var iban = dispatcherMessage.GetExtraValue<string>("Ex-GetIbanInquiryV1-Iban");
                var soapVersion = dispatcherMessage.GetExtraValue<string>("SoapVersion");
                var isPodIban = dispatcherMessage.GetExtraValue<bool>($"IsPodIban");
                string result;

                if (isPodIban)
                {
                    var podInputRequestStr = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO");

                    if (string.IsNullOrWhiteSpace(podInputRequestStr))
                        throw new MediatorException("PodResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var podInputRequest = podInputRequestStr.JsonDeserialize<PodInputRequest>();

                    if (podInputRequest?.ResultData is null)
                        dispatcherMessage.EndPointResponse = ResultOutput.CreateFailedResponse(iban, refrenceNumber);
                    else
                    {
                        if (podInputRequest.ResultData.Result.AccountStatus == "03" && dispatcherMessage.ApiOptions["Ex-CbiInquiryIbanV1-Status03To02"].ToSafeBool())
                            podInputRequest.ResultData.Result.AccountStatus = "02";

                        if (!string.IsNullOrWhiteSpace(soapVersion) && soapVersion.Equals("soap12", StringComparison.OrdinalIgnoreCase))
                            result = ResultOutput.CreatePodResponseV12(podInputRequest, iban, refrenceNumber);
                        else
                            result = ResultOutput.CreatePodResponse(podInputRequest, iban, refrenceNumber);

                        dispatcherMessage.EndPointResponse = result;

                        bool useCache = podInputRequest.ResultData.Result?.AccountOwners != null && podInputRequest.ResultData.Result.AccountOwners.Any();

                        if (useCache && dispatcherMessage.ApiOptions.TryGetValue("Ex-InquiryIbanV1-UseCache", out var useCacheStr) && useCacheStr.ToSafeBool())
                        {
                            var validCacheStatus = dispatcherMessage.ApiOptions[MediatorConst.AccountStatus]?.SplitString(",")?.ToList();
                            useCache = validCacheStatus.Any(a => a.Equals(podInputRequest.ResultData.Result.AccountStatus, StringComparison.OrdinalIgnoreCase));
                            if (useCache)
                                useCache = podInputRequest.ResultData.Result.AccountOwners.All(x => !string.IsNullOrWhiteSpace(x.FirstName) || !string.IsNullOrWhiteSpace(x.LastName));
                        }
                        if (useCache)
                            GenerateCache(dispatcherMessage, logger, requestManager, iban, soapVersion);
                    }
                    logger.LogInformation($"PodIbanV1AccountStatus:{podInputRequest?.ResultData?.Result?.AccountStatus ?? "06"}");
                }
                else
                {
                    var inquiryIbanResultStr = dispatcherMessage.GetExtraValue<string>($"InquiryIbanResponse");
                    if (string.IsNullOrWhiteSpace(inquiryIbanResultStr))
                        throw new MediatorException("CoreResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var inquiryIbanResult = inquiryIbanResultStr.JsonDeserialize<InputRequest>();

                    if (inquiryIbanResult?.ResultData == null)
                        dispatcherMessage.EndPointResponse = ResultOutput.CreateFailedResponse(iban, refrenceNumber);
                    else
                    {
                        if (inquiryIbanResult.ResultData.AccountStatus == "03" && dispatcherMessage.ApiOptions["Ex-CbiInquiryIbanV1-Status03To02"].ToSafeBool())
                            inquiryIbanResult.ResultData.AccountStatus = "02";

                        if (!string.IsNullOrWhiteSpace(soapVersion) && soapVersion.Equals("soap12", StringComparison.OrdinalIgnoreCase))
                            result = ResultOutput.CreateVersion2List(inquiryIbanResult, iban, refrenceNumber);
                        else
                            result = ResultOutput.CreateVersion1List(inquiryIbanResult, iban, refrenceNumber);

                        dispatcherMessage.EndPointResponse = result;

                        bool useCache = inquiryIbanResult.ResultData.SharedCustomers != null && inquiryIbanResult.ResultData.SharedCustomers.Any();
                        if (useCache && dispatcherMessage.ApiOptions.TryGetValue("Ex-InquiryIbanV1-UseCache", out var useCacheStr) && useCacheStr.ToSafeBool())
                        {
                            var validCacheStatus = dispatcherMessage.ApiOptions[MediatorConst.AccountStatus]?.SplitString(",")?.ToList();
                            useCache = validCacheStatus.Any(a => a.Equals(inquiryIbanResult.ResultData.AccountStatus, StringComparison.OrdinalIgnoreCase));
                            if (useCache)
                                useCache = inquiryIbanResult.ResultData.SharedCustomers.All(x => !string.IsNullOrWhiteSpace(x.Title) || !string.IsNullOrWhiteSpace(x.LastName));
                        }
                        if (useCache)
                            GenerateCache(dispatcherMessage, logger, requestManager, iban, soapVersion);
                    }

                    logger.LogInformation($"CoreIbanV1AccountStatus:{inquiryIbanResult?.ResultData?.AccountStatus ?? "06"}");
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods
        private async static void GenerateCache(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string iban, string soapVersion)
        {
            try
            {
                //var expireTime = dispatcherMessage.ApiOptions[MediatorConst.ExpireTime].ToSafeInt();

                var expireTime = dispatcherMessage.ApiOptions["Ex-GetIbanInquiryV1-RedisExpireHours"].ToSafeInt();

                var expireTimeStamp = dispatcherMessage.ApiOptions.TryGetValue("Ex-GetIbanInquiryV1-ExpireTimeSpan", out var exTimeSpan);
                if (!expireTimeStamp || string.IsNullOrEmpty(exTimeSpan))
                    exTimeSpan = "03:00:00";

                var timeNow = DateTime.Now;
                // double timeDifference;
                var time = DateTime.Parse(timeNow.AddDays(1).ToString($"yyyy/MM/dd {exTimeSpan}")) - timeNow;

                var expireTimeBySeconds = expireTime * 3600 + time.TotalSeconds;
                //timeDifference = (DateTime.Parse(timeNow.AddDays(1).ToString($"yyyy/MM/dd {expireTimeStamp}")) - timeNow).TotalSeconds;

                var cacheItem = new EsbCacheItemModel
                {
                    CacheKey = $"{MediatorConst.RedisKey}:{soapVersion}:{iban}",
                    ExpireTime = TimeSpan.FromSeconds(expireTimeBySeconds),
                    EsbCacheItem = new EsbCacheItem
                    {
                        CacheDateTime = DateTime.Now,
                        Content_Type = MediatorConst.XmlContentType,
                        Response = dispatcherMessage.EndPointResponse,
                        StatusCode = HttpStatusCode.OK
                    },
                    RequestId = dispatcherMessage.RequestId,
                };
                await requestManager.SetRequestCache(cacheItem, dispatcherMessage, true);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
            }
        }

        #endregion
    }
}
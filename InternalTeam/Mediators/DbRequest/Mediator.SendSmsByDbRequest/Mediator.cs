using Mediator.SendSmsByDbRequest.Models;
using Mediator.SendSmsByDbRequest.Shared;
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
using Mediator.SendSmsByDbRequest.Helpers;

namespace Mediator.SendSmsByDbRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                body = body.StartsWith('[') ? body : '[' + body + ']';
                var inputRequest = body.JsonDeserialize<List<RequestModel>>();

                foreach (var item in inputRequest)
                    if (item.IsBadRequest())
                        throw new MediatorException("Check Input", 1038);

                var inputCount = inputRequest.Count;
                List<string> mergeMobileWhiteList = null;

                var mergeMobileStr = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_MobileWhiteList");
                if (!string.IsNullOrEmpty(mergeMobileStr))
                    mergeMobileWhiteList = mergeMobileStr.SplitString(",").ToList();

                List<string> mergeSmsTypeList = null;

                var mergeSmsTypeStr = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_SmsTypeList");
                if (!string.IsNullOrEmpty(mergeSmsTypeStr))
                    mergeSmsTypeList = mergeSmsTypeStr.SplitString(",").ToList();

                var newRequestModels = new List<RequestModel>();
                logger.MediatorInFlowData($"mergeSmsTypeList:{mergeSmsTypeList.ToSafeJson()}");

                if (mergeSmsTypeList != null && mergeSmsTypeList.Any())
                {
                    var waiteRequestModels = new List<RequestModel>();
                    TimeSpan expireTime, mergeExpireTime;
                    var expireSec = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_ExpireRedisSec");
                    if (expireSec.ToSafeLong() != 0)
                        expireTime = TimeSpan.FromSeconds(expireSec.ToSafeLong());
                    else
                        expireTime = TimeSpan.FromSeconds(5 * 10);

                    var expireMergeSec = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_MsgExpireRedisSec");
                    if (expireMergeSec.ToSafeLong() != 0)
                        mergeExpireTime = TimeSpan.FromSeconds(expireMergeSec.ToSafeLong());
                    else
                        mergeExpireTime = TimeSpan.FromSeconds(5 * 10);

                    foreach (var mergeSmsType in mergeSmsTypeList)
                    {
                        newRequestModels.Clear();
                        var inputsToMerge = inputRequest.Where(w => !string.IsNullOrEmpty(w.TransactionNumber) && w.SmsType.ToUpper() == mergeSmsType.ToUpper())?.ToList();

                        if (inputsToMerge.AnyNotNull())
                        {
                            if (mergeMobileWhiteList.AnyNotNull())
                            {
                                var newScheduleInput = new List<RequestModel>();
                                foreach (var input in inputsToMerge)
                                    if (mergeMobileWhiteList.Any(a => a.Equals(input.MobileNumbers.First(), StringComparison.OrdinalIgnoreCase)))
                                        newScheduleInput.Add(input);

                                inputsToMerge = newScheduleInput;
                            }

                            if (inputsToMerge == null || !inputsToMerge.Any())
                                continue;
                            else
                                inputRequest = inputRequest.Except(inputsToMerge).ToList();

                            foreach (var item in inputsToMerge)
                            {
                                bool useRedisLock = false;
                                string redisKey = $"{item.SmsType.ToUpper()}:{item.MobileNumbers.First()}:{item.TransactionNumber}";
                                string smallRedisKey = redisKey.ToMD5Hash(logger);
                                try
                                {
                                    var cacheData = await requestManager.GetCachedRequest(smallRedisKey, true);
                                    if (cacheData == null)
                                    {
                                        await cacheService.GetLock(smallRedisKey);
                                        useRedisLock = true;
                                        cacheData = await requestManager.GetCachedRequest(smallRedisKey, true);
                                        if (cacheData == null)
                                        {
                                            var redisData = RedisData.Create(smallRedisKey, item.MessageBody, expireTime);
                                            await requestManager.SetRequestCache(redisData, dispatcherMessage, true);
                                            waiteRequestModels.Add(item);
                                            logger.LogInformation($"Sms {redisKey} SetCacheToMerge");
                                        }
                                    }

                                    if (cacheData != null)
                                    {
                                        if (!cacheData.Response.Equals(item.MessageBody, StringComparison.OrdinalIgnoreCase))
                                        {
                                            var tempList = CalculateMergeMessage(
                                            firstMsg: cacheData,
                                            secondMsg: item,
                                            cashRegex: CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_CashRegex"),
                                            balanceRegex: CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MergeReq_AccountBlanceRegex"),
                                            logger: logger);

                                            if (tempList != null && tempList.Any())
                                            {
                                                newRequestModels.AddRange(tempList);
                                                var redisData = RedisData.Create($"SMS:{smallRedisKey}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), mergeExpireTime);
                                                await requestManager.SetRequestCache(redisData, dispatcherMessage, true);
                                                await requestManager.RemoveRequestCached(smallRedisKey);
                                                logger.LogInformation($"Sms {redisKey} GetCacheAndMerge NewBody:{tempList.ToSafeJson()}");
                                            }
                                            else
                                            {
                                                newRequestModels.Add(RequestModel.Create(item));
                                            }
                                        }
                                        else
                                            logger.LogInformation($"Sms {redisKey} DuplicateMessage");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    logger.LogError(ex, ex.Message);
                                }
                                finally
                                {
                                    if (useRedisLock)
                                        await cacheService.ReleaseLock(redisKey);
                                }
                            }

                            if (newRequestModels.Any())
                                inputRequest.AddRange(newRequestModels);
                        }
                    }

                    int mergeCount = 0, notMergeCount = 0;
                    if (waiteRequestModels.AnyNotNull())
                    {
                        await Task.Delay((int)expireTime.TotalMilliseconds);

                        foreach (var waiteReq in waiteRequestModels)
                        {
                            string redisKey = $"{waiteReq.SmsType.ToUpper()}:{waiteReq.MobileNumbers.First()}:{waiteReq.TransactionNumber}";
                            string smallRedisKey = redisKey.ToMD5Hash(logger);
                            var cacheData = await requestManager.GetCachedRequest($"SMS:{smallRedisKey}", true);
                            if (string.IsNullOrEmpty(cacheData?.Response))
                            {
                                inputRequest.Add(waiteReq);
                                logger.LogInformation($"Sms {redisKey} NotMerged After {expireTime.Seconds} Sec");
                                notMergeCount++;
                            }
                            else
                            {
                                logger.LogInformation($"Sms {redisKey} MergedTime: {cacheData?.Response}");
                                await requestManager.RemoveRequestCached($"SMS:{smallRedisKey}");
                                mergeCount++;
                            }
                        }
                    }

                    logger.LogInformation($"Sms InputCount: {inputCount} SendCount: {inputRequest.Count} WaiteCount: {waiteRequestModels.Count} MergeCount: {mergeCount} NotMergeCount: {notMergeCount}");

                    if (!inputRequest.Any())
                    {
                        await CreateResult(dispatcherMessage, requestManager);
                        return;
                    }
                }

                if (!Enum.TryParse(dispatcherMessage.ApiOptions["BankName"], out Bank bankName) || bankName == Bank.Unknown)
                    throw new MediatorException("Wrong BankName", 0);

                logger.MediatorInFlowData($"GenerateOutputRequest-BankName:{bankName}");
                var outputRequest = OutputRequest.Create(dispatcherMessage, logger, bankName, inputRequest);
                var dbRequest = DbRequestModel.Create(
                  requestId: dispatcherMessage.RequestId,
                  connectionName: CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_ConnestionStringName"),
                  timeOut: !string.IsNullOrEmpty(dispatcherMessage.ApiOptions["SendSms_Timeout"]) ? CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_Timeout").ToSafeInt() : (int?)null,
                  maxRetryCount: CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_MaxRetryCount").ToSafeInt(),
                  commandText: outputRequest.Command,
                  parameters: outputRequest.Parameters,
                  dbKind: (DbKind)Enum.Parse(typeof(DbKind), CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_DbKind")),
                  commandOperator: (DbCommandOperator)Enum.Parse(typeof(DbCommandOperator), CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_CommandOperator")),
                  useSingletonConnection: CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_UseSingletonConnection").ToSafeBool());

                dbRequest.UseInternalConnectionPool = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_UseInternalConnectionPool", "false").ToSafeBool();

                dispatcherMessage.DbRequest = dbRequest;
                dispatcherMessage.IsSyncQueueRequest = bool.TryParse(CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_IsSyncQueueRequest"), out bool isSyncRequest) && isSyncRequest;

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
                await CreateResult(dispatcherMessage, requestManager);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private async Task CreateResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 0);
            var result = Result.Set(message);
            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

        private List<RequestModel> CalculateMergeMessage(EsbCacheItem firstMsg, RequestModel secondMsg, string cashRegex, string balanceRegex, ILogger logger)
        {
            var newData = new List<RequestModel>();
            try
            {
                var msgDataFirst = GetMessageData(firstMsg.Response, cashRegex, balanceRegex, logger);
                var msgDataSecond = GetMessageData(secondMsg.MessageBody, cashRegex, balanceRegex, logger);

                if (msgDataSecond != null && msgDataFirst != null && msgDataFirst.Cash != msgDataSecond.Cash)
                {
                    MessageData sendData = null;
                    long newCash = msgDataFirst.Cash + msgDataSecond.Cash;
                    long newAccountBalance = 0;
                    if (msgDataFirst.AccountBalance <= msgDataSecond.AccountBalance)
                    {
                        newAccountBalance = msgDataFirst.AccountBalance;
                        sendData = msgDataFirst;
                    }
                    else
                    {
                        newAccountBalance = msgDataSecond.AccountBalance;
                        sendData = msgDataSecond;
                    }
                    var newBody = GetNewMessageBody(sendData, newCash, newAccountBalance, logger);
                    newData.Add(RequestModel.Create(secondMsg, newBody));
                }
                else if (msgDataSecond != null && msgDataFirst != null && msgDataFirst.Cash == msgDataSecond.Cash)
                {
                    logger.LogWarning($"SameAmountMsgNotMerge CacheBody:{firstMsg.Response} IncomeBody:{secondMsg.MessageBody}");
                }
                else
                {
                    logger.LogWarning($"ProblemMergeMsg CacheBody:{firstMsg.Response} IncomeBody:{secondMsg.MessageBody}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
            return newData;
        }

        private MessageData GetMessageData(string body, string cashRegex, string accountBlanceRegex, ILogger logger)
        {
            try
            {
                var dic = new Dictionary<string, string>
                                        {
                                            {@"[\n]", "@@n@@" },
                                            {@"[\r]", "@@r@@" },
                                            {@"[\t]", "@@t@@" },
                                            {@"[,]", "" },
                                        };
                var message = body.RplaceSpecialChar(dic, logger).ToPersianString();
                var cash = message.GetMatch(cashRegex, logger)?.Trim();
                var accountBalance = message.GetMatch(accountBlanceRegex, logger)?.Trim();
                if (!string.IsNullOrEmpty(cash) && !string.IsNullOrEmpty(accountBalance))
                    return MessageData.CreateSuccess(body, cash.ToSafeLong(), accountBalance.ToSafeLong());
                else
                    return null;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return null;
            }
        }

        private string GetNewMessageBody(MessageData messageData, long newCash, long newAccountBalance, ILogger logger)
        {
            try
            {
                var dic = new Dictionary<string, string>
                                        {
                                            {$@"{messageData.Cash:N0}", $"{newCash:N0}"},
                                            {$@"{messageData.AccountBalance:N0}", $"{newAccountBalance:N0}"},
                                        };
                var newMessage = messageData.Body.RplaceSpecialChar(dic, logger);
                return newMessage;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return messageData.Body;
            }
        }
    }
}

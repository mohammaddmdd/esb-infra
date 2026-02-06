using Mediator.BTM.GetTransferCardToCardTransaction.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Net;
using System;

namespace Mediator.BTM.GetTransferCardToCardTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var transactionTypes = dispatcherMessage.GetExtraValue<string>(MediatorConst.TransactionKinds).JsonDeserialize<List<int>>();
            var checkSuccessStatus = dispatcherMessage.GetExtraValue<bool>(MediatorConst.CheckSuccessStatus);
            var transactionId = dispatcherMessage.GetExtraValue<string>(MediatorConst.TransactionId);
            var approvalCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.ApprovalCode);

            if (!dispatcherMessage.StaticValues.TryGetValue("Ex-Shaparak-CardTransfer-UseCache", out var useCache) || string.IsNullOrWhiteSpace(useCache))
                useCache = dispatcherMessage.ApiOptions["Ex-Shaparak-CardTransfer-UseCache"];

            if (useCache.ToSafeBool())
            {
                var redisKey = $"{MediatorConst.RedisKey}:{approvalCode}";
                var cachedData = await requestManager.GetCachedRequest(redisKey, true);
                if (!string.IsNullOrWhiteSpace(cachedData?.Response))
                {
                    dispatcherMessage.EndPointResponse = cachedData.Response;
                    dispatcherMessage.SetExtraValue(MediatorConst.TransactionResponse, dispatcherMessage.EndPointResponse);
                    dispatcherMessage.IsPreMediationStep = true;
                    logger.LogInformation($"GetDataFromCache in {dispatcherMessage.GetMediatorName()}");
                }
                else
                {
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(new
                    {
                        CheckSuccessStatus = checkSuccessStatus,
                        dispatcherMessage.RequestId,
                        TransactionId = transactionId,
                        ApprovalCode = approvalCode,
                        TransactionTypes = transactionTypes
                    }.ToJson());
                }
            }
            else
            {
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(new
                {
                    CheckSuccessStatus = checkSuccessStatus,
                    dispatcherMessage.RequestId,
                    TransactionId = transactionId,
                    ApprovalCode = approvalCode,
                    TransactionTypes = transactionTypes
                }.ToJson());
            }
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;                      
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                return;

            var result = dispatcherMessage.EndPointResponse.JsonDeserialize<BtmResponse>();
            if (result.IsSuccess)
            {
                if (result.ResultData.Count > 0)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        result.ResultData
                    }.ToJson();
                }
            }
            else
            {
                var message = await requestManager.GetResultMessageByRsCode(1016);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();
            }
            dispatcherMessage.SetExtraValue(MediatorConst.TransactionResponse, dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Bi.GetTransactionsByNid.Models;
using Mediator.Ex.Bi.GetTransactionsByNid.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Bi.GetTransactionsByNid.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Net;
using System.Collections.Generic;

//ESBEX-3028
namespace Mediator.Ex.Bi.GetTransactionsByNid
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                if (useCache)
                {
                    var redisKey = $"TaxPayer:{inputRequest.NationalCode}:{inputRequest.PageIndex}:{inputRequest.PageSize}:{inputRequest.ReferenceNumber}";

                    var cachedData = await cacheService.GetKey<string>(redisKey);
                    if (!string.IsNullOrWhiteSpace(cachedData))
                    {
                        var result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.PreviousTransactionInProgress));
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                    else
                    {
                        var expireTime = TimeSpan.FromSeconds(CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeDouble());
                        await cacheService.SetKey(redisKey, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffffff"), expireTime);
                    }
                }
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKey);
                var reportGuid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ReportGuid);
                var IsSendPagination = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsSendPagination);                
                var outputRequest = IsSendPagination.ToSafeBool() ? OutputRequest.SetWithPagination(inputRequest) : OutputRequest.Set(inputRequest);
                
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.EndPointModel.EndPointUri}key:{apiKey}/{reportGuid}?";
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse); 

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("BIResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                if (response.ResponseReport != null && response.ResponseReport.Any(x => x.ErrorCode != null || x.ErrorMessage != null))
                {
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResponseReport.Select(x => x.ErrorCode).FirstOrDefault());
                    result = Result.Create(message);
                }
                else if (response.ResponseReport is null || !response.ResponseReport.Any())
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                    result = Result.Create(message);
                }
                else
                {
                    if (response.TotalCount is null)
                        response.TotalCount = response.ResponseReport?.Count;
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);
                }
             
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.ExBiResult}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
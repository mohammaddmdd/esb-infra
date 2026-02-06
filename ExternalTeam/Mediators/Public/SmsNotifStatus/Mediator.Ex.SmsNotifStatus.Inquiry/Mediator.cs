using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.SmsNotifStatus.Inquiry.Models;
using Mediator.Ex.SmsNotifStatus.Inquiry.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SmsNotifStatus.Inquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputBody = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(inputBody))
                    inputBody = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = inputBody.JsonDeserialize<InputRequest>();

                var redisKey = $"{MediatorConst.RedisKey}:{inputRequest.MobileNumber}";
                var cachedRequest = await requestManager.GetCachedRequest(redisKey, true);

                if (!string.IsNullOrEmpty(cachedRequest?.Response) || dispatcherMessage.ApiOptions[MediatorConst.DisableDbCall].ToSafeBool())
                {
                    var response = cachedRequest?.Response == null
                        ? new Response { IsActiveNotif = true, IsActiveSms = true }
                        : cachedRequest.Response.JsonDeserialize<Response>();

                    await GenerateResult(dispatcherMessage, requestManager, (int)RsCodeType.SuccessResult, response);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    string outputRequest;
                    Dictionary<string, object> parameters;
                    var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[MediatorConst.DbKind]);
                    if (dbKind == DbKind.Oracle)
                    {
                        outputRequest = CreateOracleCommandRequest();
                        parameters = new Dictionary<string, object>() { { $":{MediatorConst.MobileNumber}", inputRequest.MobileNumber } };
                    }
                    else
                    {
                        outputRequest = CreateSqlCommandRequest();
                        parameters = new Dictionary<string, object>() { { MediatorConst.MobileNumber, inputRequest.MobileNumber } };
                    }

                    dispatcherMessage.DbRequest = DbRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                     connectionName: dispatcherMessage.ApiOptions[MediatorConst.ConnectionName],
                     timeOut: dispatcherMessage.ApiOptions[MediatorConst.TimeOutCommand].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions[MediatorConst.MaxRetryCountExecute].ToSafeInt(),
                     commandText: outputRequest,
                     parameters: parameters,
                     dbKind: dbKind,
                     commandOperator: DbCommandOperator.QueryAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions[MediatorConst.IsSingleton].ToSafeBool()
                     );
                    dispatcherMessage.SetExtraValue(MediatorConst.MobileNumber, inputRequest.MobileNumber);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.HandelException, out var isHandel) && (isHandel?.ToSafeBool() ?? false))
                {
                    logger.LogWarning("CheckServiceRedis!!!");
                    GenerateResult(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError, new Response { IsActiveSms = true });
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                    throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new Exception("CheckDbCall");

                var endPointResponse = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<Response>>();

                Response response = null;
                int rsCode;
                if (endPointResponse != null && endPointResponse.Any())
                {
                    response = endPointResponse.First();
                    rsCode = (int)RsCodeType.SuccessResult;
                    await GenerateCache(dispatcherMessage, requestManager, response);
                }
                else
                {
                    response = new Response { IsActiveNotif = true, IsActiveSms = true };
                    rsCode = (int)RsCodeType.RecordNotFoundGeneral;
                }

                await GenerateResult(dispatcherMessage, requestManager, rsCode, response);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.HandelException, out var isHandel) && (isHandel?.ToSafeBool() ?? false))
                    GenerateResult(dispatcherMessage, requestManager, (int)RsCodeType.UnknownError, new Response { IsActiveSms = true });
                else
                    throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private async Task GenerateResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode, Response response)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var result = Result.Create(message, response);

            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.SetExtraValue($@"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
        }

        private string CreateSqlCommandRequest()
        {
            return $"SELECT IsActiveSms,IsActiveNotif FROM [dbo].[SmsNotifStatus] WITH (NOLOCK) WHERE MobileNumber = @MobileNumber ";
        }

        private string CreateOracleCommandRequest()
        {
            return $@"
                      SELECT IsActiveSms,IsActiveNotif FROM dbo.SmsNotifStatus WHERE MobileNumber = :MobileNumber ";


        }

        private async Task GenerateCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response)
        {
            var mobileNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.MobileNumber);
            var expireTime = dispatcherMessage.ApiOptions[MediatorConst.ExpireTime].ToSafeInt();
            var cacheItem = new EsbCacheItemModel
            {
                CacheKey = $"{MediatorConst.RedisKey}:{mobileNumber}",
                ExpireTime = TimeSpan.FromDays(expireTime),
                EsbCacheItem = new EsbCacheItem
                {
                    CacheDateTime = DateTime.Now,
                    Content_Type = MediatorConst.JsonContentType,
                    Response = response.ToSafeJson(),
                    StatusCode = HttpStatusCode.OK
                },
                RequestId = dispatcherMessage.RequestId,
            };
            await requestManager.SetRequestCache(cacheItem, dispatcherMessage, true);
        }

        #endregion
    }
}
using System;
using Dapper;
using System.Net;
using System.Data;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.SmsNotifStatus.Upsert.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SmsNotifStatus.Upsert.Models.SubModels;

namespace Mediator.Ex.SmsNotifStatus.Upsert
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-DbKind"]);
                if (dbKind == DbKind.Oracle)
                { 
                    Dictionary<string, object> parameters;
                    parameters = new Dictionary<string, object>()
                    {
                        { "V_MobileNumber", inputRequest.MobileNumber },
                        { "V_RequestId", dispatcherMessage.RequestId },
                        { "V_Zone", SystemSettings.DispatcherOptions.CurrentZone },
                        { "V_ClientId", dispatcherMessage.ClientId },
                        { "V_IsActiveSms", inputRequest.IsActiveSms ? 1 : 0 },
                        { "V_IsActiveNotif", inputRequest.IsActiveNotif ? 1 : 0 }
                    };

                    var outputRequest = CreateOracleCommandRequest();

                    dispatcherMessage.DbRequest = DbRequestModel.Create(
                     requestId: dispatcherMessage.RequestId,
                     connectionName: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-ConnectionName"],
                     timeOut: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-TimeOutCommand"].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-MaxRetryCountExecute"].ToSafeInt(),
                     commandText: outputRequest,
                     parameters: parameters,
                     dbKind: dbKind,
                     commandOperator: DbCommandOperator.ExecuteAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-ESBTrustConnectionIsSingleton"].ToSafeBool()                     
                    );
                }
                else
                {
                    var outputRequest = CreateSqlCommandRequest();

                    Dictionary<string, object> parameters;
                    parameters = new Dictionary<string, object>()
                    {
                        { "MobileNumber", inputRequest.MobileNumber },
                        { "RequestId", dispatcherMessage.RequestId },
                        { "Zone", SystemSettings.DispatcherOptions.CurrentZone },
                        { "ClientId", dispatcherMessage.ClientId },
                        { "IsActiveSms", inputRequest.IsActiveSms },
                        { "IsActiveNotif", inputRequest.IsActiveNotif }
                    };

                    dispatcherMessage.DbRequest = DbRequestModel.Create(
                     requestId: dispatcherMessage.RequestId,
                     connectionName: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-ConnectionName"],
                     timeOut: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-TimeOutCommand"].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-MaxRetryCountExecute"].ToSafeInt(),
                     commandText: outputRequest,
                     parameters: parameters,
                     dbKind: dbKind,
                     commandOperator: DbCommandOperator.ExecuteAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-ESBTrustConnectionIsSingleton"].ToSafeBool()
                    );
                }

                dispatcherMessage.SetExtraValue("InputRequest", inputRequest);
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
                var isSuccess = dispatcherMessage.IsSuccessStatusCode;
                if (isSuccess)
                {
                    var expireInDay = dispatcherMessage.ApiOptions["Ex-SmsNotifStatus-RedisExpireTime"].ToSafeInt();
                    await SetResponseInCache(dispatcherMessage, requestManager, expireInDay);
                }

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(isSuccess ? 1 : 0)).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods        

        private string CreateSqlCommandRequest()
        {
            return
            @$" If NOT EXISTS (SELECT * FROM  [dbo].[SmsNotifStatus] with(nolock) Where MobileNumber = @MobileNumber)
            	Insert Into [dbo].[SmsNotifStatus](Id, RequestId,InsertDate,UpdateDate,[Zone],ClientId,MobileNumber,IsActiveSms,IsActiveNotif)
	            Values (NEWID(), @RequestId, GETDATE(), GETDATE(), @Zone, @ClientId, @MobileNumber, @IsActiveSms, @IsActiveNotif)
            Else
            	Update  [dbo].[SmsNotifStatus]
            	Set		RequestId = @RequestId,
            			UpdateDate = GETDATE(),
            			[Zone] = @Zone,
            			ClientId = @ClientId,
            			MobileNumber = @MobileNumber,
            			IsActiveSms = @IsActiveSms,
            			IsActiveNotif = @IsActiveNotif
			    Where   MobileNumber = @MobileNumber";
        }

        private string CreateOracleCommandRequest()
        {
            return
            @$" BEGIN MERGE INTO dbo.SmsNotifStatus target
                USING (
                    SELECT 
                        :V_MobileNumber AS MobileNumber,
                        :V_RequestId AS RequestId,
                        :V_Zone AS Zone,
                        :V_ClientId AS ClientId,
                        :V_IsActiveSms AS IsActiveSms,
                        :V_IsActiveNotif AS IsActiveNotif
                    FROM dual
                ) src
                ON (target.MobileNumber = src.MobileNumber)
                WHEN MATCHED THEN
                    UPDATE SET
                        target.RequestId = src.RequestId,
                        target.UpdateDate = sysdate,
                        target.Zone = src.Zone,
                        target.ClientId = src.ClientId,
                        target.IsActiveSms = src.IsActiveSms,
                        target.IsActiveNotif = src.IsActiveNotif
                WHEN NOT MATCHED THEN
                    INSERT (Id, RequestId, InsertDate, UpdateDate, Zone, ClientId, MobileNumber, IsActiveSms, IsActiveNotif)
                    VALUES (sys_guid(), src.RequestId, sysdate, sysdate, src.Zone, src.ClientId, src.MobileNumber, src.IsActiveSms, src.IsActiveNotif);                                
                Commit; END;
            ";
        }        

        private async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int expireInMinutes)
        {
            var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
            var cacheObj = new EsbCacheItemModel
            {
                CacheKey = $"SmsNotifStatus:{inputRequest.MobileNumber}",
                ExpireTime = TimeSpan.FromDays(expireInMinutes),
                RequestId = dispatcherMessage.RequestId,
                EsbCacheItem = new EsbCacheItem
                {
                    Response = CacheData.Set(inputRequest).ToSafeJson(),
                    CacheDateTime = DateTime.Now,
                    Content_Type = "application/json",
                    StatusCode = HttpStatusCode.OK
                }
            };

            await requestManager.SetRequestCache(cacheObj, dispatcherMessage, true);
        }

        #endregion
    }
}
using Mediator.Ex.In.Ahkam.AccountBlockUnBlock.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountBlockUnBlock.Result.Models;
using Mediator.Ex.In.Ahkam.AccountBlockUnBlock.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.AccountBlockUnBlock.Result
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");

                var response = isBlock
                  ? dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.BLOCKDEPOSITAMOUNT")
                  : dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.UNBLOCKDEPOSITAMOUNT");
                var calculateResultExtra = dispatcherMessage.GetExtraValue<object>(AhkamConsts.SiaghCalculateResult);

                var result = response?.JsonDeserialize<Response>();

                if (isBlock)
                {
                    if (string.IsNullOrEmpty(response) || result.IsSuccess)
                    {
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.SetExtraValue(AhkamConsts.SiaghCalculateResult, string.Empty);
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    else
                    {
                        logger.MediatorInFlowData($"BlockReq Core Res: {result.Message}");
                        var esbAndAhkamCodes = dispatcherMessage.StaticValues["MapEsbCodeToAhkam"];
                        var ahkamCodeRsCode = MapToAhkam(result.RsCode, esbAndAhkamCodes);
                        throw new MediatorException(result.Message, ahkamCodeRsCode);
                    }
                }
                else
                {
                    var inProgressSkipMinOption = dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt();
                    var skipUnblockDepositAmount = dispatcherMessage.GetExtraValue<bool>("SkipUnblockDepositAmount");
                    var redisKeyBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyBlockValue");
                    var redisKeyUnblock = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");
                    var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);
                    var commandTxt = string.Empty;
                    var dbParams = new Dictionary<string, object>();

                    if (((calculateResultExtra is null && string.IsNullOrEmpty(response)) || (result != null && result.IsSuccess)) && !skipUnblockDepositAmount)
                    {
                        if (!string.IsNullOrEmpty(redisKeyBlock))
                        {

                            var redisDataBlock = dispatcherMessage.GetExtraValue<string>("RedisBlockValue")?.JsonDeserialize<RedisData>();

                            if (dbKind == DbKind.Oracle)
                            {
                                commandTxt = GetOracleUpdateQuery(state: 1);
                                dbParams.Add(":l_trx_Id", redisDataBlock.TrxId);

                            }
                            else if (dbKind == DbKind.Sql)
                            {
                                commandTxt = GetSqlUpdateQuery(state: 1);
                                dbParams.Add("TrxId", redisDataBlock.TrxId);
                            }

                            dispatcherMessage.DbRequest = DbRequestModel.Create(
                              requestId: dispatcherMessage.RequestId,
                              connectionName: dispatcherMessage.ApiOptions["ESBTrustConnectionName"],
                              timeOut: dispatcherMessage.ApiOptions["InquiryTrxTimeOutCommand"].ToSafeInt(),
                              maxRetryCount: dispatcherMessage.ApiOptions["InquiryTrxMaxRetryCountExecute"].ToSafeInt(),
                              commandText: commandTxt,
                              parameters: dbParams,
                              commandOperator: DbCommandOperator.ExecuteAsync,
                              dbKind: dbKind,
                              useSingletonConnection: dispatcherMessage.ApiOptions["ESBTrustConnectionIsSingleton"].ToSafeBool()
                              );
                            dispatcherMessage.SetExtraValue("SuccessUnblockExistBlockInRedis", true);
                        }
                        else
                        {
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;
                            dispatcherMessage.SetExtraValue(AhkamConsts.SiaghCalculateResult, string.Empty);
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }

                    }
                    else if ((skipUnblockDepositAmount || calculateResultExtra is "AccountInquiryNotRealRequest") && !string.IsNullOrEmpty(redisKeyBlock))
                    {
                        var redisDataBlock = dispatcherMessage.GetExtraValue<string>("RedisBlockValue")?.JsonDeserialize<RedisData>();

                        if (redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption) < DateTime.Now)
                        {
                            await cacheService.RemoveKey(redisKeyBlock);
                            logger.MediatorInFlowData($"BlockReq ({redisKeyBlock}) DelRedis {redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption)}");

                            if (dbKind == DbKind.Oracle)
                            {
                                commandTxt = GetOracleUpdateQuery(state: 2);
                                dbParams.Add(":l_trx_Id", redisDataBlock.TrxId);

                            }
                            else if (dbKind == DbKind.Sql)
                            {
                                commandTxt = GetSqlUpdateQuery(state: 2);
                                dbParams.Add("TrxId", redisDataBlock.TrxId);
                            }

                            dispatcherMessage.DbRequest = DbRequestModel.Create(
                              requestId: dispatcherMessage.RequestId,
                              connectionName: dispatcherMessage.ApiOptions["ESBTrustConnectionName"],
                              timeOut: dispatcherMessage.ApiOptions["InquiryTrxTimeOutCommand"].ToSafeInt(),
                              maxRetryCount: dispatcherMessage.ApiOptions["InquiryTrxMaxRetryCountExecute"].ToSafeInt(),
                              commandText: commandTxt,
                              parameters: dbParams,
                              commandOperator: DbCommandOperator.ExecuteAsync,
                              dbKind: dbKind,
                              useSingletonConnection: dispatcherMessage.ApiOptions["ESBTrustConnectionIsSingleton"].ToSafeBool()
                              );
                        }
                        else
                        {
                            logger.MediatorInFlowData($"BlockReq Retry Until:{redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption)} AhkamCode:0");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else if (!string.IsNullOrEmpty(redisKeyUnblock))
                    {
                        var redisDataUnblock = dispatcherMessage.GetExtraValue<string>("RedisUnblockValue")?.JsonDeserialize<RedisData>();
                        if (redisDataUnblock.InsertTime.AddMinutes(inProgressSkipMinOption) < DateTime.Now)
                        {
                            await cacheService.RemoveKey(redisKeyUnblock);
                            logger.MediatorInFlowData($"UnBlockReq ({redisKeyUnblock}) DelRedis {redisDataUnblock.InsertTime.AddMinutes(inProgressSkipMinOption)}");

                            if (dbKind == DbKind.Oracle)
                            {
                                commandTxt = GetOracleUpdateQuery(state: 2);
                                dbParams.Add(":l_trx_Id", redisDataUnblock.TrxId);
                            }
                            else if (dbKind == DbKind.Sql)
                            {
                                commandTxt = GetSqlUpdateQuery(state: 2);
                                dbParams.Add("TrxId", redisDataUnblock.TrxId);
                            }

                            dispatcherMessage.DbRequest = DbRequestModel.Create(
                              requestId: dispatcherMessage.RequestId,
                              connectionName: dispatcherMessage.ApiOptions["ESBTrustConnectionName"],
                              timeOut: dispatcherMessage.ApiOptions["InquiryTrxTimeOutCommand"].ToSafeInt(),
                              maxRetryCount: dispatcherMessage.ApiOptions["InquiryTrxMaxRetryCountExecute"].ToSafeInt(),
                              commandText: commandTxt,
                              parameters: dbParams,
                              commandOperator: DbCommandOperator.ExecuteAsync,
                              dbKind: dbKind,
                              useSingletonConnection: dispatcherMessage.ApiOptions["ESBTrustConnectionIsSingleton"].ToSafeBool()
                              );
                        }
                        else
                        {
                            logger.MediatorInFlowData($"UnBlockReq Retry Until:{redisDataUnblock.InsertTime.AddMinutes(inProgressSkipMinOption)} AhkamCode:0");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq Core Res: {result.Message}");
                        var esbAndAhkamCodes = dispatcherMessage.StaticValues["MapEsbCodeToAhkam"];
                        var ahkamCodeRsCode = MapToAhkam(result.RsCode, esbAndAhkamCodes);
                        throw new MediatorException(result.Message, ahkamCodeRsCode);
                    }
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, (int)RsCodeTypes.UnknownError);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var successUnblockExistBlockRedis = dispatcherMessage.GetExtraValue<bool>("SuccessUnblockExistBlockInRedis");
            if (successUnblockExistBlockRedis)
            {
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.EndPointResponse = string.Empty;
            }
            else
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                else
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
            }
        }

        #region Private Methods

        private int MapToAhkam(int rsCode, string esbAndAhkamCodes)
        {
            if (string.IsNullOrEmpty(esbAndAhkamCodes)) return 0;

            var codes = esbAndAhkamCodes.Split(',');
            foreach (var code in codes)
            {
                var codeRsCode = code.Split(':');
                if (codeRsCode.FirstOrDefault() == rsCode.ToString()) return codeRsCode.LastOrDefault().ToSafeInt();
            }

            return 0;
        }

        private string GetOracleUpdateQuery(int state)
        {
            var query = @$"BEGIN UPDATE TRANSACTION.TRANSACTIONS
                           SET STATE ={state} , UPDATEDDATETIME = (SELECT SYSDATE FROM DUAL)
                           WHERE TRANSACTIONID = :l_trx_Id;Commit; END;";
            return query;
        }
        private string GetSqlUpdateQuery(int state)
        {
            var query = @$"UPDATE [Transaction].[Transactions]
                          SET [State] = {state} , UpdatedDateTime = GETDATE()
                          WHERE TransactionId = @TrxId";
            return query;
        }
        #endregion
    }
}
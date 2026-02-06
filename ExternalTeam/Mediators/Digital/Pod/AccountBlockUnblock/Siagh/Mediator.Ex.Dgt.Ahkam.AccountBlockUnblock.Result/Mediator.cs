using Mediator.Ex.Dgt.Ahkam.AccountBlock.Result.Models;
using Mediator.Ex.Dgt.Ahkam.AccountBlock.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.Ex.Dgt.Ahkam.AccountBlockUnblock.Result.Helpers;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Dgt.Ahkam.AccountBlockUnblock.Result.Models;

namespace Mediator.Ex.Dgt.Ahkam.AccountBlockUnblock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");

                var response = isBlock
                  ? dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.BLOCKACCOUNT")
                  : dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.UNBLOCKCUSTOMERACCOUNT");

                var result = response?.JsonDeserialize<AccountBlockUnblockResponse>();

                if (isBlock)
                {
                    if (string.IsNullOrEmpty(response) || result.IsSuccess)
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.SetExtraValue(AhkamConsts.SiaghCalculateResult, string.Empty);
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    else
                    {
                        logger.MediatorInFlowData($"BlockReq Pod Res: {result.Message}");
                        var esbAndAhkamCodes = dispatcherMessage.StaticValues["MapEsbCodeToAhkam"];
                        await ThrowExceptionByPodRsCode(dispatcherMessage, requestManager, result);
                    }
                }
                else
                {
                    var redisKeyBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyBlockValue");
                    var redisKeyUnblock = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");

                    var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);
                    var commandTxt = string.Empty;
                    var dbParams = new Dictionary<string, object>();

                    if (string.IsNullOrEmpty(response) || result.IsSuccess)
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
                    else if (!string.IsNullOrEmpty(redisKeyBlock))
                    {
                        var redisDataBlock = dispatcherMessage.GetExtraValue<string>("RedisBlockValue")?.JsonDeserialize<RedisData>();

                        if (redisDataBlock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt()) < DateTime.Now)
                        {
                            await cacheService.RemoveKey(redisKeyBlock);
                            logger.MediatorInFlowData($"BlockReq ({redisKeyBlock}) DelRedis {redisDataBlock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())}");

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
                            logger.MediatorInFlowData($"BlockReq Retry Until:{redisDataBlock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())} AhkamCode:0");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else if (!string.IsNullOrEmpty(redisKeyUnblock))
                    {
                        var redisDataUnblock = dispatcherMessage.GetExtraValue<string>("RedisUnblockValue")?.JsonDeserialize<RedisData>();
                        if (redisDataUnblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt()) < DateTime.Now)
                        {
                            await cacheService.RemoveKey(redisKeyUnblock);
                            logger.MediatorInFlowData($"UnBlockReq ({redisKeyUnblock}) DelRedis {redisDataUnblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())}");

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
                            logger.MediatorInFlowData($"UnBlockReq Retry Until:{redisDataUnblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())} AhkamCode:0");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq Pod Res: {result.Message}");
                        var esbAndAhkamCodes = dispatcherMessage.StaticValues["MapEsbCodeToAhkam"];
                        await ThrowExceptionByPodRsCode(dispatcherMessage, requestManager, result);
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
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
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

        private async Task ThrowExceptionByPodRsCode(DispatcherMessage dispatcherMessage, IRequestManager requestManager, AccountBlockUnblockResponse accountResponse)
        {
            var podDgtRsCodes = dispatcherMessage.ApiOptions["Ex-AccountBlockUnBlockResult-MappedESBCodesToPodSiagh"];
            if (podDgtRsCodes.Contains(accountResponse.RsCode.ToSafeString()))
            {
                var podDgtRsCodeList = podDgtRsCodes.Split(",").ToList();
                if (podDgtRsCodeList.Select(x => x.Split(':')[0]).Contains(accountResponse.RsCode.ToSafeString()))
                {
                    foreach (var rscode in podDgtRsCodeList)
                    {
                        var codeItems = rscode.Split(':');
                        if (accountResponse.RsCode == codeItems[0].ToSafeInt())
                        {
                            if (codeItems[1].Contains('*'))
                            {
                                var esbRsCodes = codeItems[1].Split('*');
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, esbRsCodes[1].ToSafeInt(), esbRsCodes[0].ToSafeInt());
                            }
                            else if (codeItems[1] == "0")
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);

                            else
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", codeItems[1].ToSafeInt());
                        }
                    }
                }
                else
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
            else
                throw new MediatorException(accountResponse.Message, 0);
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
            var query = @$"UPDATE[Transaction].[Transactions]
                          SET[State] = {state} , UpdatedDateTime = GETDATE()
                          WHERE TransactionId = @TrxId";
            return query;
        }
        #endregion
    }
}

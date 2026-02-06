using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Result.Helpers;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Result.Models;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Result
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");

                var response = isBlock
                  ? dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.BLOCKAMOUNTFORSIAGH")
                  : dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.UNBLOCKAMOUNTFORSIAGH");

                var result = response?.JsonDeserialize<Response>();
                if (result?.RsCode == 1735)
                {
                    if (!isBlock)
                    {
                        var redisKeyBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyBlockValue");
                        if (!string.IsNullOrWhiteSpace(redisKeyBlock))
                            await cacheService.RemoveKey(redisKeyBlock);

                        var redisKeyUnblock = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");
                        if (!string.IsNullOrWhiteSpace(redisKeyUnblock))
                            await cacheService.RemoveKey(redisKeyUnblock);
                    }
                    logger.MediatorInFlowData(isBlock ? "BlockReq" : "UnBlockReq" + " Letter ExistInCore AhkamCode:5");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                }

                if (result?.RsCode == 5107 || result?.RsCode == 5109)
                {
                    if (isBlock)
                    {
                        logger.MediatorInFlowData("BlockReq OfflineLetter ExistInCore AhkamCode:14");
                    }
                    else
                    {
                        logger.MediatorInFlowData("UnBlockReq UnblockOp OfflineLetter ExistInCore AhkamCode:14");

                        var redisKeyBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyBlockValue");
                        if (!string.IsNullOrWhiteSpace(redisKeyBlock))
                            await cacheService.RemoveKey(redisKeyBlock);

                        var redisKeyUnblock = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");
                        if (!string.IsNullOrWhiteSpace(redisKeyUnblock))
                            await cacheService.RemoveKey(redisKeyUnblock);
                    }
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);
                }

                if (isBlock)
                {
                    if (string.IsNullOrWhiteSpace(response) || (result != null && result.IsSuccess))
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
                    var redisKeyNFBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyNotFoundBlockValue");
                    var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);

                    var commandTxt = string.Empty;
                    var dbParams = new Dictionary<string, object>();

                    var calculateResultExtra = dispatcherMessage.GetExtraValue<object>(AhkamConsts.SiaghCalculateResult);                    

                    if (((calculateResultExtra is null && string.IsNullOrWhiteSpace(response)) || (result != null && result.IsSuccess)) && !skipUnblockDepositAmount)
                    {
                        if (!string.IsNullOrWhiteSpace(redisKeyBlock))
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

                            dispatcherMessage.SetExtraValue("SuccessUnblockExistBlockInRedis", true);
                            dispatcherMessage.DbRequest = CreateDbRequestModel(dispatcherMessage, dbParams, commandTxt, dbKind);
                        }
                        else
                        {
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;
                            dispatcherMessage.SetExtraValue(AhkamConsts.SiaghCalculateResult, string.Empty);
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                    }
                    else if ((skipUnblockDepositAmount || calculateResultExtra is "AccountInquiryNotRealRequest") && !string.IsNullOrWhiteSpace(redisKeyBlock))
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

                            dispatcherMessage.DbRequest = CreateDbRequestModel(dispatcherMessage, dbParams, commandTxt, dbKind);
                        }
                        else
                        {
                            logger.MediatorInFlowData($"BlockReq Retry Until:{redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption)} AhkamCode:0");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(redisKeyNFBlock))
                    {
                        logger.MediatorInFlowData($"UnblockReq RedisNotFoundBlock");
                        var redisDataBlock = dispatcherMessage.GetExtraValue<string>("RedisNotFoundBlockValue")?.JsonDeserialize<RedisData>();

                        if (redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption) < DateTime.Now)
                        {
                            await cacheService.RemoveKey(redisKeyBlock);
                            logger.MediatorInFlowData($"BlockReq ({redisKeyBlock}) DelRedis {redisDataBlock.InsertTime.AddMinutes(inProgressSkipMinOption)}");
                            logger.MediatorInFlowData($"UnblockReq Block Trx Not Exists In ESB, State AhkamCode:11 BlockTrxId:{redisDataBlock.TrxId}");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                        }
                        else
                        {
                            logger.MediatorInFlowData($"UnblockReq Block Trx Not Exists In ESB, State AhkamCode:0 BlockTrxId:{redisDataBlock.TrxId}");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(redisKeyBlock))
                    {
                        logger.MediatorInFlowData($"UnBlockReq RedisKeyblock has value.");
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

                            dispatcherMessage.DbRequest = CreateDbRequestModel(dispatcherMessage, dbParams, commandTxt, dbKind);
                        }
                        else
                        {
                            logger.MediatorInFlowData($"UnblockReq Block Trx Exists In ESB With InProgress State AhkamCode:0 BlockTrxId:{redisDataBlock.TrxId}");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(redisKeyUnblock))
                    {
                        logger.MediatorInFlowData($"UnBlockReq RedisKeyUnblock has value.");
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

                            dispatcherMessage.DbRequest = CreateDbRequestModel(dispatcherMessage, dbParams, commandTxt, dbKind);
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
                        throw new MediatorException(result.Message, MapToAhkam(result.RsCode, esbAndAhkamCodes));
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

        private static int MapToAhkam(int rsCode, string esbAndAhkamCodes)
        {
            if (string.IsNullOrWhiteSpace(esbAndAhkamCodes))
                return 0;

            foreach (var code in esbAndAhkamCodes.SplitString(","))
            {
                var codeRsCode = code.SplitString(":");
                if (codeRsCode.FirstOrDefault() == rsCode.ToString())
                    return codeRsCode.LastOrDefault().ToSafeInt();
            }

            return 0;
        }

        private static string GetOracleUpdateQuery(int state)
        {
            var query = @$"BEGIN UPDATE TRANSACTION.TRANSACTIONS
                           SET STATE ={state} , UPDATEDDATETIME = (SELECT SYSDATE FROM DUAL)
                           WHERE TRANSACTIONID = :l_trx_Id;Commit; END;";
            return query;
        }

        private static string GetSqlUpdateQuery(int state)
        {
            var query = @$"UPDATE [Transaction].[Transactions]
                          SET [State] = {state} , UpdatedDateTime = GETDATE()
                          WHERE TransactionId = @TrxId";
            return query;
        }

        private static DbRequestModel CreateDbRequestModel(DispatcherMessage dispatcherMessage, Dictionary<string, object> dbParams, string commandTxt, DbKind dbKind)
        {
            return DbRequestModel.Create(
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
        #endregion
    }
}

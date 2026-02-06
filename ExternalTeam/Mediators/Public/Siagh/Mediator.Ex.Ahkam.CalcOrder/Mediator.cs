using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Ahkam.CalcOrder.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Ahkam.CalcOrder.Helpers;
using Mediator.Ex.Ahkam.CalcOrder.Shared;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Ahkam.CalcOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                var bankId = dispatcherMessage.ApiOptions[CalcOrderConsts.BankId];
                var edghamBankCodes = dispatcherMessage.ApiOptions.ContainsKey(CalcOrderConsts.EdghamBankCodes)
                    ? dispatcherMessage.ApiOptions[CalcOrderConsts.EdghamBankCodes]?.SplitString(",")
                    : null;

                var ahkamOrganizationValues = dispatcherMessage.StaticValues[CalcOrderConsts.AhkamOrganizations].SplitString(",")?.ToList();
                var isBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.BlockDepositAmount", StringComparison.OrdinalIgnoreCase) || f.Equals("Mediator.Dgt.Pod.CorePlatform.BlockAccount", StringComparison.OrdinalIgnoreCase)) >= 0;
                var isUnBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.UnblockDepositAmount", StringComparison.OrdinalIgnoreCase) || f.Equals("Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount", StringComparison.OrdinalIgnoreCase)) >= 0;

                await inputRequest.Validate(logger, requestManager, ahkamOrganizationValues, bankId, edghamBankCodes, body, isBlock, isUnBlock);

                if (isBlock)
                {
                    var blockTrxId = await CheckBlockCreateTransactionId(dispatcherMessage, requestManager, logger, inputRequest);
                    dispatcherMessage.SetExtraValue("AhkamBlockTrxIdOrder", blockTrxId);
                }
                else if (isUnBlock)
                {
                    var blockAmount = await CheckBlockedGetAmountForUnBlock(dispatcherMessage, requestManager, logger, cacheService, inputRequest);
                    dispatcherMessage.SetExtraValue("AhkamBlockedTrxAmountOrder", blockAmount);
                    await CheckUnblockTransaction(dispatcherMessage, requestManager, cacheService, logger, inputRequest);
                }

                dispatcherMessage.SetExtraValue("IsBlock", isBlock);
                dispatcherMessage.SetExtraValue("IsUnBlock", isUnBlock);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)AhkamRscodeType.UnknownError);
            }
        }

        #region PrivateMethod

        private async Task<string> CheckBlockCreateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.LetterNumber}/{requestItem.AccountNumber}";
            var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var blockTrxData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!blockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"BlockReq CheckTrxFailedBTS RsCode:{blockTrxData.RsCode}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, blockTrxData.RsCode, 0);
            }

            if (!blockTrxData.IsExists && dispatcherMessage.ApiOptions[CalcOrderConsts.IsActiveExternalDbCall].ToSafeBool())
            {
                var externalData = await GetTrxFromExternalDbAsync(dispatcherMessage, logger, requestManager, blockTrxId);
                if (externalData != null && externalData.IsSuccess && externalData.IsExists)
                    blockTrxData = externalData;
            }

            if (blockTrxData.IsExists)
            {
                if (blockTrxData?.Response?.State == TransactionState.Success)
                {
                    logger.MediatorInFlowData($"BlockReq Duplicate Already Been Success AhkamCode:5 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                }
                else if (blockTrxData?.Response?.State == TransactionState.InProgress)
                {
                    logger.MediatorInFlowData($"Previous Trx InProgress AhkamCode:0 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
                else if (blockTrxData?.Response?.State == TransactionState.Reversing)
                {
                    logger.MediatorInFlowData($"Previous Trx InReversing AhkamCode:0 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(blockTrxId);
            if (!getTran.IsSuccess)
            {
                logger.MediatorInFlowData($"BlockReq GetTrxFailedBTS TrxId:{blockTrxId}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, getTran.RsCode, 0);
            }

            return getTran.TransactionId;
        }

        private async Task CheckUnblockTransaction(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService, ILogger logger, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.AccountNumber}/{requestItem.BlockLetterNumber}/Unblock";
            var unblockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var unBlockTrxData = await requestManager.CheckTransactionIdExistanse(unblockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!unBlockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"UnBlockReq CheckTrxFailedBTS RsCode:{unBlockTrxData.RsCode} unBlockTrxId:{unblockTrxId}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, unBlockTrxData.RsCode, 0);
            }

            if (!unBlockTrxData.IsExists && dispatcherMessage.ApiOptions[CalcOrderConsts.IsActiveExternalDbCall].ToSafeBool())
            {
                var externalData = await GetTrxFromExternalDbAsync(dispatcherMessage, logger, requestManager, unblockTrxId);
                if (externalData != null && externalData.IsSuccess && externalData.IsExists)
                    unBlockTrxData = externalData;
            }

            if (unBlockTrxData.IsExists)
            {
                if (unBlockTrxData?.Response?.State != null && unBlockTrxData?.Response?.State == TransactionState.Success)
                {
                    var reqBody = unBlockTrxData.Response.ReqBody.Split("***<");

                    var property = JObject.Parse(reqBody.FirstOrDefault()).Properties().FirstOrDefault(x => x.Name == "LetterNumber");
                    if (property != null)
                    {
                        var letterNumber = property.Value.ToSafeString();
                        if (letterNumber.Trim() == requestItem.LetterNumber.Trim())
                        {
                            logger.MediatorInFlowData($"UnBlock Req Duplicate Already Been Success AhkamCode:5 unBlockTrxId:{unblockTrxId}");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                        }
                        else
                        {
                            logger.MediatorInFlowData($"UnBlock Req Duplicate Already Been Success By Diff LetterNumber:{letterNumber} AhkamCode:17 unBlockTrxId:{unblockTrxId}");
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 17);
                        }
                    }
                }
                else if (unBlockTrxData?.Response?.State != null && unBlockTrxData?.Response?.State == TransactionState.InProgress)
                {
                    var redisKey = $"Ahkam:InProgressUnBlockTrx:{unblockTrxId}";
                    var redisData = await cacheService.GetKey<string>(redisKey);

                    if (string.IsNullOrEmpty(redisData))
                    {
                        redisData = RedisData.Create(unblockTrxId).ToJson();
                        await cacheService.SetKey(
                            redisKey,
                            RedisData.Create(unblockTrxId).ToJson(),
                            TimeSpan.FromHours(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressTrxRedisTTLHours"].ToSafeDouble()));
                    }

                    dispatcherMessage.SetExtraValue("RedisUnblockValue", redisData);
                    dispatcherMessage.SetExtraValue("RedisKeyUnblockValue", redisKey);
                }
                else if (unBlockTrxData?.Response?.State == TransactionState.Reversing)
                {
                    logger.MediatorInFlowData($"UnBlock Req InReversing AhkamCode:0 unBlockTrxId:{unblockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
            }
        }

        private async Task<decimal> CheckBlockedGetAmountForUnBlock(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.BlockLetterNumber}/{requestItem.AccountNumber}";
            var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var blockTrxData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
            logger.LogInformation($"CheckBlockedGetAmountForUnBlock - blockTrx isSuccess: {blockTrxData.IsSuccess} isExists: {blockTrxData.IsExists}");
            if (!blockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"UnBlockReq CheckTrxFailedBTS RsCode:{blockTrxData.RsCode}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, blockTrxData.RsCode, 0);
            }

            if (!blockTrxData.IsExists)
            {
                var externalDbConfig = dispatcherMessage.ApiOptions[CalcOrderConsts.IsActiveExternalDbCall];
                logger.LogInformation($"IsActiveExternalDbCall: {externalDbConfig}.");
                if (externalDbConfig.ToSafeBool())
                {
                    var externalData = await GetTrxFromExternalDbAsync(dispatcherMessage, logger, requestManager, blockTrxId);
                    if (externalData != null && externalData.IsSuccess && externalData.IsExists)
                        blockTrxData = externalData;
                }
            }

            decimal blockedAmount = 0;

            if (!blockTrxData.IsExists)
            {
                logger.MediatorInFlowData($"UnBlockReq Block Trx {blockTrxId} NotExist In ESB");
                var redisKey = $"Ahkam:NotFoundBlockTrx:{blockTrxId}";
                var redisData = await cacheService.GetKey<string>(redisKey);

                if (string.IsNullOrEmpty(redisData))
                {
                    redisData = RedisData.Create(blockTrxId).ToJson();
                    await cacheService.SetKey(
                        redisKey,
                        RedisData.Create(blockTrxId).ToJson(),
                        TimeSpan.FromHours(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressTrxRedisTTLHours"].ToSafeDouble()));
                }

                dispatcherMessage.SetExtraValue("RedisNotFoundBlockValue", redisData);
                dispatcherMessage.SetExtraValue("RedisKeyNotFoundBlockValue", redisKey);
            }
            else
            {
                if (blockTrxData.Response.State == TransactionState.Success)
                {
                    blockedAmount = ExtractAmount(blockTrxData);
                    logger.MediatorInFlowData($"UnblockReq GetBlockAmount Db BlockAmount:{blockedAmount} BlockTrxId:{blockTrxId}");
                }
                else if (blockTrxData.Response.State == TransactionState.InProgress)
                {
                    logger.MediatorInFlowData($"UnblockReq Block Trx InProgress BlockTrxId:{blockTrxId}");

                    var ignoreTime = blockTrxData.Response.InsertDate.AddMilliseconds(dispatcherMessage.GetRequestTimeout().TotalMilliseconds);

                    if (ignoreTime > DateTime.Now)
                    {
                        logger.MediatorInFlowData($"UnblockReq Ignore Until {ignoreTime} AhkamCode:0");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                    }
                    var redisKey = $"Ahkam:InProgressBlockTrx:{blockTrxId}";
                    var redisData = await cacheService.GetKey<string>(redisKey);

                    if (string.IsNullOrEmpty(redisData))
                    {
                        redisData = RedisData.Create(blockTrxId).ToJson();
                        await cacheService.SetKey(
                            redisKey,
                            RedisData.Create(blockTrxId).ToJson(),
                            TimeSpan.FromHours(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressTrxRedisTTLHours"].ToSafeDouble()));
                    }

                    dispatcherMessage.SetExtraValue("RedisBlockValue", redisData);
                    dispatcherMessage.SetExtraValue("RedisKeyBlockValue", redisKey);

                    blockedAmount = ExtractAmount(blockTrxData);
                    logger.MediatorInFlowData($"UnBlockReq Block Trx InProgress ({redisKey}) AddRedis Waiting:{DateTime.Now.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())},GetBlockAmount Db BlockAmount:{blockedAmount} BlockTrxId:{blockTrxId}");
                }
                else if (blockTrxData.Response.State == TransactionState.Reversing)
                {
                    //blockedAmount = ExtractAmount(blockTrxData);
                    //logger.MediatorInFlowData($"UnblockReq Block Trx InReversing GetBlockAmount Db BlockAmount:{blockedAmount} BlockTrxId:{blockTrxId}");
                    logger.MediatorInFlowData($"UnblockReq Block Trx Reversing AhkamCode:0 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
                else if (blockTrxData.Response.State == TransactionState.Failed)
                {
                    logger.MediatorInFlowData($"UnblockReq Block Trx Failed AhkamCode:11 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                }
                else if (blockTrxData.Response.State == TransactionState.Reversed)
                {
                    logger.MediatorInFlowData($"UnblockReq Block Trx Reversed AhkamCode:11 BlockTrxId:{blockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                }
                else
                    logger.MediatorInFlowData($"UnblockReq GetBlockAmount State:{blockTrxData.Response.State} BlockTrxId:{blockTrxId}");

            }
            return blockedAmount;
        }

        private static decimal ExtractAmount(GetExistsTranasctionModel blockTrxData)
        {
            decimal blockedAmount;
            var reqBody = blockTrxData.Response.ReqBody.Split("***<");
            var property = JObject.Parse(reqBody.FirstOrDefault()).Properties().FirstOrDefault(x => x.Name == "BlockAmount");
            blockedAmount = property?.Value == null ? 0 : Convert.ToDecimal(property.Value);
            return blockedAmount;
        }

        #endregion

        #region PrivateMethods

        private async Task<GetExistsTranasctionModel> GetTrxFromExternalDbAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string trxId)
        {
            try
            {
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[CalcOrderConsts.DbKind]);
                string commandTxt = string.Empty;
                Dictionary<string, object> parameters = null;
                if (dbKind == DbKind.Oracle)
                {
                    commandTxt = ExternalDbCommand.GetTrxFromOracle();
                    parameters = new Dictionary<string, object>() { { ":TRANSACTIONID", trxId } };
                }
                else
                {
                    commandTxt = ExternalDbCommand.GetTrxFromSql();
                    parameters = new Dictionary<string, object>() { { "TRANSACTIONID", trxId } };
                }

                var dbRequest = DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions[CalcOrderConsts.DbConnectionName],
                timeOut: dispatcherMessage.ApiOptions[CalcOrderConsts.DbTimeOutCommand].ToSafeInt(),
                maxRetryCount: dispatcherMessage.ApiOptions[CalcOrderConsts.DbMaxRetryCountExecute].ToSafeInt(),
                commandText: commandTxt,
                parameters: parameters,
                dbKind: (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[CalcOrderConsts.DbKind]),
                commandOperator: DbCommandOperator.QueryAsync,
                useSingletonConnection: dispatcherMessage.ApiOptions[CalcOrderConsts.DbConnectionIsSingleton].ToSafeBool());

                var response = await CallDataBase(dispatcherMessage, logger, requestManager, dbRequest);

                return response;
            }
            catch (Exception ex)
            {
                logger.LogError($"AhkamGetTrxFromExternalDbAsync {ex.Message}", ex);
                return null;
            }
        }

        private async Task<GetExistsTranasctionModel> CallDataBase(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, DbRequestModel dbRequest)
        {
            GetExistsTranasctionModel result = new() { IsSuccess = false };
            try
            {
                var response = await requestManager.DirectDbCall(dbRequest, dispatcherMessage.ClientId, dispatcherMessage.RequestId, dispatcherMessage.ApiOptions[CalcOrderConsts.DbRequestQueueName]);
                if (response != null)
                {
                    if (response.IsSuccess)
                    {
                        logger.LogInformation($@"Res State: {response.State} -- ResTime: {response.ProxyResponseTime} -- Body: {response.Body}");

                        var dataList = response.Body.JsonDeserialize<List<ExternalTransactionResponse>>();
                        if (dataList == null || !dataList.Any())
                            throw new MediatorException("ErrorInExternalDbCall", 0);

                        var data = dataList.FirstOrDefault();

                        if (data == null)
                        {
                            result = new GetExistsTranasctionModel
                            {
                                IsExists = false,
                                IsSuccess = true,
                            };
                        }
                        else
                        {
                            result = new GetExistsTranasctionModel
                            {
                                IsExists = true,
                                IsSuccess = true,
                                Response = new TransactionSmallViewModel
                                {
                                    ReqBody = data.RequestBody,
                                    InsertDate = data.InsertDate,
                                    State = data.State,
                                    RsCode = data.RsCode
                                }
                            };
                        }
                        return result;
                    }
                    else
                        logger.LogWarning($@"Res State: {response.State} -- ResTime: {response.ProxyResponseTime}");
                }
                else
                    logger.LogWarning("responseMessage null");

                if (response?.State == QueueResponseState.TimeOut)
                    throw new MediatorException("ReqTimeout", 804);
                else
                    throw new MediatorException("ReqFailed", 805);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning($"AhkamCallExternalDb {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                logger.LogError($"AhkamCallExternalDb {ex.Message}", ex);
            }
            return result;
        }

        #endregion
    }
}
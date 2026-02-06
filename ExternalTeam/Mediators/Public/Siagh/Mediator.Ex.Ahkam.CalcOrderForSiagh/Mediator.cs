using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Ahkam.CalcOrderForSiagh.Models;
using Mediator.Ex.Ahkam.CalcOrderForSiagh.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Ahkam.CalcOrderForSiagh.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.Ahkam.CalcOrderForSiagh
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
                var isBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.In.core.BlockAmountForSiagh", StringComparison.OrdinalIgnoreCase)) >= 0;
                var isUnBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.In.core.UnBlockAmountForSiagh", StringComparison.OrdinalIgnoreCase)) >= 0;

                await inputRequest.Validate(requestManager, ahkamOrganizationValues, bankId, edghamBankCodes, body, isBlock, isUnBlock);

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

        private static async Task<string> CheckBlockCreateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.LetterNumber}/{requestItem.AccountNumber}";
            var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var blockTrxData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!blockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"BlockReq CheckTrxFailedBTS RsCode:{blockTrxData.RsCode}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, blockTrxData.RsCode, 0);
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

        private static async Task CheckUnblockTransaction(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService, ILogger logger, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.AccountNumber}/{requestItem.BlockLetterNumber}/Unblock";
            var unblockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var unBlockTrxData = await requestManager.CheckTransactionIdExistanse(unblockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!unBlockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"UnBlockReq CheckTrxFailedBTS RsCode:{unBlockTrxData.RsCode} unBlockTrxId:{unblockTrxId}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, unBlockTrxData.RsCode, 0);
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

                    logger.MediatorInFlowData($"UnBlockReq Trx InProgress ({redisKey}) AddRedis Waiting:{DateTime.Now.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())}, unBlockTrxId:{unblockTrxId}");
                }
                else if (unBlockTrxData?.Response?.State == TransactionState.Reversing)
                {
                    logger.MediatorInFlowData($"UnBlock Req InReversing AhkamCode:0 unBlockTrxId:{unblockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
            }
        }

        private static async Task<decimal?> CheckBlockedGetAmountForUnBlock(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.BlockLetterNumber}/{requestItem.AccountNumber}";
            var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var blockTrxData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            if (!blockTrxData.IsSuccess)
            {
                logger.MediatorInFlowData($"UnBlockReq CheckTrxFailedBTS RsCode:{blockTrxData.RsCode}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, blockTrxData.RsCode, 0);
            }

            decimal? blockedAmount = null;
            //نباید توی اینجا چک بشه
            //if (!blockTrxData.IsExists){}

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

            return blockedAmount;
        }

        private static decimal? ExtractAmount(GetExistsTranasctionModel blockTrxData)
        {
            decimal? blockedAmount;
            var reqBody = blockTrxData.Response.ReqBody.Split("***<");
            var property = JObject.Parse(reqBody.FirstOrDefault()).Properties().FirstOrDefault(x => x.Name == "BlockAmount");
            blockedAmount = property?.Value == null ? null : Convert.ToDecimal(property.Value);
            return blockedAmount;
        }

        #endregion
    }
}
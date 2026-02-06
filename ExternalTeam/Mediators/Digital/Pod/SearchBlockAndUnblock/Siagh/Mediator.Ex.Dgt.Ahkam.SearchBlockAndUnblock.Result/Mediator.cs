using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Helpers;
using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models;
using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models.ResultModels;
using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Result.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");
                var searchBlockAndUnblockLetter = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.GETBLOCKINFO")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();

                if (searchBlockAndUnblockLetter == null || !searchBlockAndUnblockLetter.IsSuccess)
                {
                    logger.MediatorInFlowData($"PodSearchBlockAndUnblockLetter Failed RsCode:{searchBlockAndUnblockLetter?.RsCode} AhkamCode:0");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, searchBlockAndUnblockLetter?.RsCode ?? 0, 0);
                }

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
                if (isUnBlock)
                {
                    var outputRequest = await CreateUnblockReq(dispatcherMessage, logger, requestManager, cacheService, inputRequest, searchBlockAndUnblockLetter);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.UNBLOCKCUSTOMERACCOUNT", outputRequest.ToSafeJson());
                }
                else if (isBlock)
                {
                    var outputRequest = await CreateBlockReq(dispatcherMessage, logger, requestManager, inputRequest, searchBlockAndUnblockLetter);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.BLOCKACCOUNT", outputRequest.ToSafeJson());
                }

                dispatcherMessage.IsPreMediationStep = true;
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

        #region PrivateMethods

        private ResultBlockInfo GetLetter(SearchBlockAndUnblockLetterResponse letterResponse, string letterCause, string letterNumber, string organization)
        {
            return letterResponse.ResultData?.Result?.Where(x => x.LetterInfo?.CauseValue?.ToUpper() == letterCause && x.LetterInfo?.Number == letterNumber && x.LetterInfo?.Organization == organization)?.FirstOrDefault();
        }

        private async Task<OutputRequest> CreateBlockReq(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, InputRequest inputRequest, SearchBlockAndUnblockLetterResponse letterResponse)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-Block-AccountBlockUnblock-LetterCause");

            var Blockedletter = GetLetter(letterResponse, letterCause, inputRequest.LetterNumber, inputRequest.Organization);
            if (Blockedletter != null)
            {
                logger.MediatorInFlowData("BlockReq Letter Exist In SearchBlockAndUnblockLetterPod AhkamCode:14");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);
            }

            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-Block-AccountBlockUnblock-LetterTitle");
            var currency = dispatcherMessage.GetValStaticOrApiOption("Ex-Block-AccountBlockUnblock-Currency");
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

            var podAccountBlock = PodAccountBlockUnblock.Set(currency, letterTitle, dateNow, letterCause);

            var outputRequest = OutputRequest.Create(inputRequest, podAccountBlock, dispatcherMessage.GetExtraValue<string>("AhkamBlockTrxIdOrder"));

            return outputRequest;
        }

        private async Task<OutputRequest> CreateUnblockReq(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService, InputRequest inputRequest, SearchBlockAndUnblockLetterResponse searchBlockAndUnblockLetter)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-Unblock-AccountBlockUnblock-LetterCause");

            var BlockedletterResult = GetLetter(searchBlockAndUnblockLetter, letterCause, inputRequest.BlockLetterNumber, inputRequest.Organization);
            if (BlockedletterResult == null)
            {
                var redisKeyNFBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyNotFoundBlockValue");
                if (!string.IsNullOrEmpty(redisKeyNFBlock))
                {
                    var redisDataNFblock = dispatcherMessage.GetExtraValue<string>("RedisNotFoundBlockValue")?.JsonDeserialize<RedisData>();
                    if (redisDataNFblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt()) < DateTime.Now)
                    {
                        await cacheService.RemoveKey(redisKeyNFBlock);
                        logger.MediatorInFlowData($"UnBlockReq ({redisKeyNFBlock}) DelRedis {redisDataNFblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())} AhkamCode:11");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                    }
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq Retry Until:{redisDataNFblock.InsertTime.AddMinutes(dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt())} AhkamCode:0");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                    }
                }
                else
                {
                    logger.MediatorInFlowData($"UnBlockReq Block NotFound In SearchBlockAndUnblockLetterPod AhkamCode:11");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                }
            }

            var unblockedLetter = BlockedletterResult.UnblockInfoList?.Where(u => u.UnblockInfoLetter?.CauseValue.ToUpper() == letterCause && u.UnblockInfoLetter?.Number == inputRequest.LetterNumber && u.UnblockInfoLetter?.Organization == inputRequest.Organization)?.FirstOrDefault();
            if (unblockedLetter != null)
            {
                logger.MediatorInFlowData("UnBlockReq UnblockOp Letter Exist In SearchBlockAndUnblockLetterPod AhkamCode:14");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);//5
            }

            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-Unblock-AccountBlockUnblock-LetterTitle");
            var currency = dispatcherMessage.GetValStaticOrApiOption("Ex-Unblock-AccountBlockUnblock-Currency");
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

            var transactionId = $"{inputRequest.Organization}/{inputRequest.AccountNumber}/{inputRequest.BlockLetterNumber}/Unblock";
            var unBlockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, transactionId)).TrxId;

            var getTran = await dispatcherMessage.GetTransactionIdVer02(unBlockTrxId);
            if (!getTran.IsSuccess)
            {
                logger.MediatorInFlowData($"UnblockTrx {unBlockTrxId} {(getTran.Response?.State == null ? "CheckBts" : "")}");
                var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");

                if (!string.IsNullOrEmpty(redisKey) && getTran.Response?.State == TransactionState.InProgress)
                {
                    getTran.IsSuccess = true;
                    dispatcherMessage.TransactionId = unBlockTrxId;
                }
                else
                {
                    logger.MediatorInFlowData($"UnblockTrx {unBlockTrxId} {$"State:{getTran.Response.State}"} AhkamCode:0");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, getTran.RsCode, 0);
                }
            }

            var podAccountBlock = PodAccountBlockUnblock.Set(currency, letterTitle, dateNow, letterCause);

            var outputRequest = OutputRequest.Create(inputRequest, podAccountBlock, getTran.TransactionId);

            return outputRequest;
        }

        #endregion
    }
}
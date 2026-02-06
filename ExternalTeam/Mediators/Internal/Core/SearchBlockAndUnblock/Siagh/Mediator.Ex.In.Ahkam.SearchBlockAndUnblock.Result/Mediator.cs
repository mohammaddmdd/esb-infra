using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Result.Helpers;
using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        private static long _trackingCode;

        public static long TrackingCode
        {
            get
            {
                if (_trackingCode == 0)
                    _trackingCode = DateTime.Now.Ticks.ToString().Remove(0, 5).ToSafeLong() * new Random().Next(100, 1000);

                _trackingCode = Interlocked.Increment(ref _trackingCode);

                return $"{SystemSettings.RequestManagerOptions.RefNumberPrefix}{_trackingCode}".ToSafeLong();
            }
            set
            {
                _trackingCode = value;
            }
        }

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");
                var letterResponse = dispatcherMessage.GetExtraValue<string>("SearchBlockAndUnblockLetter")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();

                if (letterResponse == null || !letterResponse.IsSuccess)
                {
                    logger.MediatorInFlowData($"SearchBlockAndUnblockLetter Failed RsCode:{letterResponse?.RsCode} AhkamCode:0");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, letterResponse?.RsCode ?? 0, 0);
                }
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var depositNumber = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(depositNumber))
                {
                    logger.MediatorInFlowData($"AccountInfo DepositNumber Empty AhkamCode:0");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
                }

                dispatcherMessage.IsPreMediationStep = true;

                if (isUnBlock)
                {
                    var outputRequest = await CreateUnblockReq(dispatcherMessage, logger, requestManager, cacheService, inputRequest, letterResponse, depositNumber);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.UNBLOCKDEPOSITAMOUNT", outputRequest.ToSafeJson());
                }
                else if (isBlock)
                {
                    var outputRequest = await CreateBlockReq(dispatcherMessage, logger, requestManager, inputRequest, letterResponse, depositNumber);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.BLOCKDEPOSITAMOUNT", outputRequest.ToSafeJson());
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


        #region PrivateMethod

        private BlockLetterVO GetLetter(SearchBlockAndUnblockLetterResponse letterResponse, string letterNumber, string organization, string operationName, string CauseCode, bool checkOrganInCoreLetter, ILogger logger = null)
        {
            BlockLetterVO letter = null;

            var letters = letterResponse.ResultData?
                .Where(x => x.CauseCode.ToLower() == CauseCode.ToLower()
                && x.OperationName.Replace(" ", string.Empty) == operationName?.Replace(" ", string.Empty) && x.Number == letterNumber)
                ?.ToList();

            if (letters != null && letters.Any())
            {
                if (checkOrganInCoreLetter)
                    letter = letters.FirstOrDefault(x => x.Context?.ToLower().Split(new string[] { "organization" }, StringSplitOptions.None)?.LastOrDefault()?.Trim() == organization);
                else
                    letter = letters.FirstOrDefault();

                if (logger != null && letter == null)
                    logger.MediatorInFlowData($"NotFindBlockLetterByOrganInCore CountLettrsWithoutOrgan:{letters.Count()} Organ:{organization}");
            }

            return letter;
        }

        private async Task<OutputRequest> CreateUnblockReq(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService, InputRequest inputRequest, SearchBlockAndUnblockLetterResponse letterResponse, string depositNumber)
        {
            var checkOrganInCoreLetter = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-CheckOrganInCoreLetter", "true").ToSafeBool();
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-LetterCause");
            var esbBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var unblockLetter = GetLetter(letterResponse, inputRequest.LetterNumber, inputRequest.Organization, AhkamOperation.UnblockOperation, letterCause, checkOrganInCoreLetter);
            if (unblockLetter != null)
            {
                if (unblockLetter.BranchCode == esbBranch)
                {
                    logger.MediatorInFlowData("UnBlockReq UnblockOp OnlineLetter ExistInCore AhkamCode:5");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                }
                else
                {
                    logger.MediatorInFlowData("UnBlockReq UnblockOp OfflineLetter ExistInCore AhkamCode:14");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);
                }
            }

            var blockedAmount = dispatcherMessage.GetExtraValue<decimal>("AhkamBlockedTrxAmountOrder");

            var blockLetter = GetLetter(letterResponse, inputRequest.BlockLetterNumber, inputRequest.Organization, AhkamOperation.BlockOperation, letterCause, checkOrganInCoreLetter, logger);
            if (blockLetter != null)
            {
                logger.MediatorInFlowData($"UnBlockReq Block FoundInCore");
                blockedAmount = blockLetter.Amount.ToSafeDecimal();
            }
            else
            {
                var redisKeyNFBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyNotFoundBlockValue");
                var redisKeyBlock = dispatcherMessage.GetExtraValue<string>("RedisKeyBlockValue");
                var inProgressSkipMin = dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt();

                if (!string.IsNullOrEmpty(redisKeyNFBlock))
                {
                    var redisDataNFblock = dispatcherMessage.GetExtraValue<string>("RedisNotFoundBlockValue")?.JsonDeserialize<RedisData>();
                    if (redisDataNFblock.InsertTime.AddMinutes(inProgressSkipMin) < DateTime.Now)
                    {
                        await cacheService.RemoveKey(redisKeyNFBlock);
                        logger.MediatorInFlowData($"UnBlockReq NotFoundBlock ({redisKeyNFBlock}) DelRedis {redisDataNFblock.InsertTime.AddMinutes(inProgressSkipMin)} AhkamCode:11");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                    }
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq NotFoundBlock Retry:{redisDataNFblock.InsertTime.AddMinutes(inProgressSkipMin)} AhkamCode:0");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                    }
                }
                else if (!string.IsNullOrEmpty(redisKeyBlock))
                {
                    var redisDataBlock = dispatcherMessage.GetExtraValue<string>("RedisBlockValue")?.JsonDeserialize<RedisData>();
                    if (redisDataBlock.InsertTime.AddMinutes(inProgressSkipMin) < DateTime.Now)
                    {
                        logger.MediatorInFlowData($"UnBlockReq InProgBlock NotInCore Retry Finish:{redisDataBlock.InsertTime.AddMinutes(inProgressSkipMin)} SkipStepUnblock");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.In.Ahkam.AccountBlockUnBlock.Result");
                        dispatcherMessage.SetExtraValue("SkipUnblockDepositAmount", true);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq InProgBlock NotInCore Retry:{redisDataBlock.InsertTime.AddMinutes(inProgressSkipMin)} AhkamCode:0");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                    }
                }
                else
                {
                    if (blockedAmount > 0)
                        logger.MediatorInFlowData($"UnBlockReq Block NotFoundInCoreExistInESB");
                    else
                    {
                        logger.MediatorInFlowData($"UnBlockReq Block NotFoundInEsb&Core");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                    }
                }
            }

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

            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-LetterTitle");
            var haspassword = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-Haspassword");
            var password = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-Password");
            var swiftCode = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-SwiftCode");
            var contextImage = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-ContextImage");
            var deadlineDate = PersianDateTimeHelper.Now.AddDays(1).ToString("yyyy/MM/dd");
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

            var outputRequest = OutputRequestUnblock.Create(
                inputRequest,
                depositNumber,
                getTran.TransactionId,
                blockedAmount,
                dateNow,
                letterTitle.ToSafeString(),
                $"Organization {inputRequest.Organization}",
                 dateNow,
                deadlineDate,
                letterCause.ToSafeString(),
                contextImage.ToSafeString(),
                swiftCode.ToSafeString(),
                haspassword.ToSafeBool(),
                password.ToSafeString(),
                TrackingCode);

            return outputRequest;
        }

        private async Task<OutputRequest> CreateBlockReq(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, InputRequest inputRequest, SearchBlockAndUnblockLetterResponse letterResponse, string depositNumber)
        {
            var checkOrganInCoreLetter = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-CheckOrganInCoreLetter", "true").ToSafeBool();
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterCause");
            var letter = GetLetter(letterResponse, inputRequest.LetterNumber, inputRequest.Organization, AhkamOperation.BlockOperation, letterCause, checkOrganInCoreLetter);
            var esbBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            if (letter != null)
            {
                if (letter.BranchCode == esbBranch)
                {
                    logger.MediatorInFlowData("BlockReq Letter ExistInCore AhkamCode:5");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 5);
                }
                else
                {
                    logger.MediatorInFlowData("BlockReq Letter ExistInCore AhkamCode:14");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 14);
                }
            }

            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterTitle");
            var haspassword = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Haspassword");
            var password = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Password");
            var swiftCode = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-SwiftCode");
            var letterContext = inputRequest.Description + $"Organization {inputRequest.Organization}";
            var deadlineDate = inputRequest.DueDate;
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

            var outputRequest = OutputRequestBlock.Create(
                 inputRequest,
                 depositNumber,
                 dispatcherMessage.GetExtraValue<string>("AhkamBlockTrxIdOrder"),
                 dateNow,
                 letterTitle.ToSafeString(),
                 letterContext.ToSafeString(),
                 dateNow,
                 deadlineDate,
                 letterCause.ToSafeString(),
                 swiftCode.ToSafeString(),
                 haspassword.ToSafeBool(),
                 password.ToSafeString(),
                 TrackingCode);

            return outputRequest;
        }

        #endregion
    }
}

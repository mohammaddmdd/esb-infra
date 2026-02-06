using System.Net;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.In.Core.GetAccountInfoLight.Shared;
using Mediator.Ex.In.Core.GetAccountInfoLight.Models;
using Mediator.Ex.In.Core.GetAccountInfoLight.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-2994
//ESBEX-3368
namespace Mediator.Ex.In.Core.GetAccountInfoLight
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();
                dispatcherMessage.SetExtraValue(MediatorConst.InputRequest, body);

                var bankId = dispatcherMessage.ApiOptions[MediatorConst.BankId];
                var edghamBankCodes = dispatcherMessage.ApiOptions.ContainsKey(MediatorConst.EdghamBankCodes)
                    ? dispatcherMessage.ApiOptions[MediatorConst.EdghamBankCodes]?.SplitString(",")
                    : null;

                var ahkamOrganizationValues = dispatcherMessage.StaticValues[MediatorConst.AhkamOrganizations].SplitString(",")?.ToList();
                var isBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.In.Core.BlockAmountForSiagh", StringComparison.OrdinalIgnoreCase) || f.Equals("Mediator.Dgt.Pod.CorePlatform.BlockAccount", StringComparison.OrdinalIgnoreCase)) >= 0;
                var isUnBlock = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.In.Core.UnBlockAmountForSiagh", StringComparison.OrdinalIgnoreCase) || f.Equals("Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount", StringComparison.OrdinalIgnoreCase)) >= 0;
                var letterNumberLenght = dispatcherMessage.GetValStaticOrApiOption("LetterNumberLength", "16");
                logger.LogInformation($"letterNumberLenght: {letterNumberLenght}");
                await inputRequest.Validate(logger, requestManager, ahkamOrganizationValues, bankId, edghamBankCodes, body, isBlock, isUnBlock, letterNumberLenght);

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

                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)AhkamRsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    logger.LogError("GetAccountInfoLightResponseIsEmpty.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                {
                    logger.LogError("GetAccountInfoLightResponseIsNull.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
                }

                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");
                if (isBlock || isUnBlock)
                {
                    if (!dispatcherMessage.IsSuccessStatusCode)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        throw new MediatorException(message.FaMessage, 0);
                    }

                    if (response.ResultData?.AccountStatus?.Code != null)
                    {
                        if (response.ResultData.AccountStatus.Code == 9)
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.AccountFrozen);
                    }
                }

                var inputRequest = dispatcherMessage.GetExtraValue<string>(MediatorConst.InputRequest)?.JsonDeserialize<InputRequest>();

                var successResult = string.Empty;

                if (response.IsSuccess)
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.ActiveAvailableAmountForBlock, out var isActive)
                        && isActive.ToSafeBool()
                        && response.ResultData != null)
                    {
                        response.ResultData.AvailableAmount = !string.IsNullOrWhiteSpace(response.ResultData.AvailableAmountForBlock)
                            ? response.ResultData.AvailableAmountForBlock.ToSafeDecimal()
                            : null;
                    }

                    successResult = await GenerateSuccessAccountInfo(dispatcherMessage, requestManager, logger, response, inputRequest, isBlock, isUnBlock);
                }
                else
                    await ManageUnsuccessAccountInfoResult(dispatcherMessage, requestManager, response);

                if (string.IsNullOrWhiteSpace(successResult))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);

                else if (!isBlock && !isUnBlock)
                    dispatcherMessage.EndPointResponse = successResult;

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(MediatorConst.AccountInquiryException, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
            }
        }

        #region Generate Order For GetAccountInfoLight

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

            if (!blockTrxData.IsExists && dispatcherMessage.ApiOptions[MediatorConst.IsActiveExternalDbCall].ToSafeBool())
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

            if (!unBlockTrxData.IsExists && dispatcherMessage.ApiOptions[MediatorConst.IsActiveExternalDbCall].ToSafeBool())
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
                    else
                    {
                        var getTran = await dispatcherMessage.GetTransactionIdVer02(unblockTrxId);
                        if (!getTran.IsSuccess)
                        {
                            logger.MediatorInFlowData($"UnblockTrx {unblockTrxId} {(getTran.Response?.State == null ? "CheckBts" : "")}");
                            if (getTran.Response?.State == TransactionState.InProgress)
                            {
                                getTran.IsSuccess = true;
                                dispatcherMessage.TransactionId = unblockTrxId;
                            }
                            else
                            {
                                logger.MediatorInFlowData($"UnblockTrx {unblockTrxId} {$"State:{getTran.Response.State}"} AhkamCode:0");
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, getTran.RsCode, 0);
                            }
                        }
                    }

                    dispatcherMessage.SetExtraValue("RedisUnblockValue", redisData);
                    dispatcherMessage.SetExtraValue("RedisKeyUnblockValue", redisKey);
                }
                else if (unBlockTrxData?.Response?.State == TransactionState.Reversing)
                {
                    logger.LogInformation($"UnBlock Req InReversing AhkamCode:0 unBlockTrxId:{unblockTrxId}");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 0);
                }
            }
        }

        private async Task<decimal?> CheckBlockedGetAmountForUnBlock(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService, InputRequest requestItem)
        {
            var tid = $"{requestItem.Organization}/{requestItem.BlockLetterNumber}/{requestItem.AccountNumber}";
            var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;
            var blockTrxData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

            logger.LogInformation($"CheckBlockedGetAmountForUnBlock - blockTrx isSuccess: {blockTrxData.IsSuccess} isExists: {blockTrxData.IsExists}");
            if (!blockTrxData.IsSuccess)
            {
                logger.LogInformation($"UnBlockReq CheckTrxFailedBTS RsCode:{blockTrxData.RsCode}");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, blockTrxData.RsCode, 0);
            }

            if (!blockTrxData.IsExists)
            {
                var externalDbConfig = dispatcherMessage.ApiOptions[MediatorConst.IsActiveExternalDbCall];
                logger.LogInformation($"IsActiveExternalDbCall: {externalDbConfig}.");
                if (externalDbConfig.ToSafeBool())
                {
                    var externalData = await GetTrxFromExternalDbAsync(dispatcherMessage, logger, requestManager, blockTrxId);
                    if (externalData != null && externalData.IsSuccess && externalData.IsExists)
                        blockTrxData = externalData;
                }
            }

            decimal? blockedAmount = null;
            var inProgressSkipMin = dispatcherMessage.ApiOptions["Ex-CalcOrder-InProgressSkipMin"].ToSafeInt();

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
                else
                {
                    var redisDataNFblock = redisData.JsonDeserialize<RedisData>();
                    if (redisDataNFblock.InsertTime.AddMinutes(inProgressSkipMin) < DateTime.Now)
                    {
                        await cacheService.RemoveKey(redisKey);
                        logger.MediatorInFlowData($"UnBlockReq NotFoundBlock ({redisKey}) DelRedis {redisDataNFblock.InsertTime.AddMinutes(inProgressSkipMin)} AhkamCode:11");
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 11);
                    }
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

                    //var ignoreTime = blockTrxData.Response.InsertDate.AddMilliseconds(dispatcherMessage.GetRequestTimeout().TotalMilliseconds);
                    var ignoreTime = blockTrxData.Response.InsertDate.AddMilliseconds(dispatcherMessage.ApiOptions["Ex-GetAccInfoLight-RequestTimeout"].ToSafeInt());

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
                    else
                    {
                        var redisDataBlock = redisData.JsonDeserialize<RedisData>();
                        if (redisDataBlock.InsertTime.AddMinutes(inProgressSkipMin) < DateTime.Now)
                        {
                            logger.MediatorInFlowData($"UnBlockReq InProgBlock NotInCore Retry Finish:{redisDataBlock.InsertTime.AddMinutes(inProgressSkipMin)} SkipStepUnblock");
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Result");
                            dispatcherMessage.SetExtraValue("SkipUnblockDepositAmount", true);
                            dispatcherMessage.IsPreMediationStep = true;
                        }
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

        #region Check GetAccountInfoLight Result

        private static async Task<string> GenerateSuccessAccountInfo(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, Response response, InputRequest inputRequest, bool isBlock, bool isUnBlock)
        {
            var successResult = string.Empty;

            RemoveSepahMediator(dispatcherMessage);
            var accountOwnershipType = response?.ResultData?.AccountOwnershipType;

            if (accountOwnershipType is null)
            {
                logger.LogWarning("accountInfoLightRes AccountOwnershipType is null");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.UnknownError);
            }

            await inputRequest.ValidatePersonType(requestManager, accountOwnershipType);

            if (!response.ResultData.IsRial.ToSafeBool())
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.CurrencyAccount);


            var customers = response.ResultData.CustomerList;

            if (customers is null || !customers.Any())
            {
                logger.LogError("ResponseCustomerListIsNull");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.UnknownError);
            }

            var (hasPerson, customer) = ManagePerson(inputRequest, customers);

            if (hasPerson)
            {
                // bool isActive = CheckIsActive(inputRequest.PersonType, managePerson.customer);
                // if (isActive)
                // {
                var resultByActive = CreateResultByIsActive(inputRequest, response, inputRequest.IsReal);
                successResult = resultByActive.ToJson();
                // }
                //else
                //   await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.DeclaredPersonIdIsInactive, (int)AhkamRsCodeType.UnknownError);
            }
            else
            {
                if (isBlock || isUnBlock || response.ResultData.AccountStatus.Code != (int)AccountStatusType.ClosedBy21Rule)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.DepositOwnerDoeNotMatchWithDepositNumber);
            }

            if (!isBlock && !isUnBlock)
            {
                if (response.ResultData.AccountStatus is null)
                {
                    logger.LogWarning("ResponseAccountStatusIsNull.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.UnknownError);
                }

                if (response.ResultData.AccountStatus.Code == (int)AccountStatusType.ClosedBy21Rule)
                    successResult = CreateSuccessModel(response).ToJson();
            }

            if (isBlock)
            {
                if (response.ResultData.AvailableAmount == 0 || inputRequest.BlockAmount > response.ResultData.AvailableAmount)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.NoAvailableAmountForWithraw);
            }

            if (!inputRequest.IsReal.GetValueOrDefault() && (isBlock || isUnBlock))
                SetSuccessBlockUnblockResult(dispatcherMessage);

            return successResult;
        }

        private static void RemoveSepahMediator(DispatcherMessage dispatcherMessage)
        {
            var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
            if (index != -1)
                dispatcherMessage.MediatorNamespaces.RemoveAt(index);
        }

        private static async Task ManageUnsuccessAccountInfoResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response)
        {
            var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
            if (isSepahBank && (response?.RsCode == (int)RsCodeType.InvalidDepositNumber || response?.RsCode == (int)RsCodeType.InvalidIbanNumber))
            {
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                dispatcherMessage.IsPreMediationStep = true;
                return;
            }

            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-AccountInquiryResult-MappedESBCodesToAhkam", out string rsCodeMappings))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", MapToAhkam(response.RsCode, rsCodeMappings));
            else
                throw new MediatorException(response?.Message, (int)AhkamRsCodeType.UnknownError);
        }

        private static AccountInquiryResponse CreateResultByIsActive(InputRequest inputRequest, Response response, bool? isReal)
        {
            AccountInquiryResponse successResult;
            if (!isReal.GetValueOrDefault())
                successResult = AccountInquiryResponse.CreateNotRealResponse(inputRequest.PersonCode);
            else
                successResult = CreateSuccessModel(response);

            return successResult;
        }

        private static (bool hasPerson, Customer customer) ManagePerson(InputRequest inputRequest, List<Customer> customerList)
        {
            bool hasPerson = false;
            var customer = new Customer();
            var personType = inputRequest.PersonType.ToSafeInt();

            if (personType == (int)PersonTypes.RealPerson)
                hasPerson = customerList.Any(c => c.CustomerType == CustomerType.RealCustomer && c.NationalCode == inputRequest.PersonCode);

            if (personType == (int)PersonTypes.LegalPerson)
            {
                customer = customerList.FirstOrDefault(c => c.CustomerType == CustomerType.LegalCustomer && c.NationalId == inputRequest.PersonCode);
                hasPerson = customer != null;
            }
            if (personType is ((int)PersonTypes.ForeignPerson) or ((int)PersonTypes.ForeignLegalPerson))
            {
                var personCode = inputRequest.PersonCode.ToSafeLong();
                customer = customerList.FirstOrDefault(c => (c.CustomerType == CustomerType.ForeignLegalCustomer || c.CustomerType == CustomerType.ForeignRealCustomer)
                && (c.UniversalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode));

                hasPerson = customer != null;
            }
            return (hasPerson, customer);
        }

        //private static bool CheckIsActive(string personType, Customer customer)
        //{
        //    bool isActive = true;
        //    if (customer != null)
        //    {
        //        if (personType.ToSafeInt() == (int)PersonTypes.LegalPerson)
        //            isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString() || customer.State == "true";

        //        if (personType.ToSafeInt() == (int)PersonTypes.ForeignPerson || personType.ToSafeInt() == (int)PersonTypes.ForeignLegalPerson)
        //            if (customer.CustomerType == CustomerType.ForeignLegalCustomer)
        //                isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString() || customer.State == "true";
        //    }

        //    return isActive;
        //}

        private static AccountInquiryResponse CreateSuccessModel(Response getaccountInfoLightInput)
        {
            var personList = GetPersonList(getaccountInfoLightInput?.ResultData);
            return AccountInquiryResponse.Create(getaccountInfoLightInput, personList);
        }

        private static List<Person> GetPersonList(GetAccountInfoLightResultData resultData)
        {
            var personList = new List<Person>();
            if (resultData != null && resultData.CustomerList != null)
                personList.AddRange(resultData.CustomerList?.Select(customer =>
                {
                    var ownerPercent = resultData.CustomerPortions?.FirstOrDefault(portion => portion.CustomerNumber == customer.Cid)?.Portion ?? 0;
                    var person = Person.Create(customer, ownerPercent);
                    return person;
                }).ToList());
            return personList ?? null;
        }

        private static void SetSuccessBlockUnblockResult(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointResponse = string.Empty;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", "AccountInquiryNotRealRequest");
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count - 1;
            return;
        }

        private static int MapToAhkam(int rsCode, string esbAndAhkamCodes)
        {
            if (string.IsNullOrEmpty(esbAndAhkamCodes)) return 0;

            var mappings = esbAndAhkamCodes
                            .SplitString(",").Select(c => c.SplitString(":"))
                            .ToDictionary(d => d[0].ToSafeInt(), d => d[1].ToSafeInt());

            mappings.TryGetValue(rsCode, out int ahkamCode);

            return ahkamCode;
        }

        #endregion

        #region PrivateMethods

        private async Task<GetExistsTranasctionModel> GetTrxFromExternalDbAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string trxId)
        {
            try
            {
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[MediatorConst.DbKind]);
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
                connectionName: dispatcherMessage.ApiOptions[MediatorConst.DbConnectionName],
                timeOut: dispatcherMessage.ApiOptions[MediatorConst.DbTimeOutCommand].ToSafeInt(),
                maxRetryCount: dispatcherMessage.ApiOptions[MediatorConst.DbMaxRetryCountExecute].ToSafeInt(),
                commandText: commandTxt,
                parameters: parameters,
                dbKind: (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[MediatorConst.DbKind]),
                commandOperator: DbCommandOperator.QueryAsync,
                useSingletonConnection: dispatcherMessage.ApiOptions[MediatorConst.DbConnectionIsSingleton].ToSafeBool());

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
                var response = await requestManager.DirectDbCall(dbRequest, dispatcherMessage.ClientId, dispatcherMessage.RequestId, dispatcherMessage.ApiOptions[MediatorConst.DbRequestQueueName]);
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
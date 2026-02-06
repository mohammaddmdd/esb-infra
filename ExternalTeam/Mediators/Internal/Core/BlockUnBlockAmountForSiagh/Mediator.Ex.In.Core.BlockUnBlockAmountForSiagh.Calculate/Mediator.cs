using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Models.SubModels;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Helpers;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Shared;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System.Net;
using System;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate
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
                var currentMediatorIndex = dispatcherMessage.MediatorIndex;
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");

                var getAccountInfoLightInputRequestStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.GetAccountInfoLightMediatorName}");
                if (string.IsNullOrWhiteSpace(getAccountInfoLightInputRequestStr))
                {
                    logger.LogError("GetAccountInfoLightResponseIsEmpty.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
                }

                var getAccountInfoLightInputRequest = getAccountInfoLightInputRequestStr.JsonDeserialize<GetAccountInfoLightInputRequest>();
                if (getAccountInfoLightInputRequest is null)
                {
                    logger.LogError("GetAccountInfoLightResponseIsNull.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
                }

                if (isBlock || isUnBlock)
                {
                    if (!dispatcherMessage.IsSuccessStatusCode)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        throw new MediatorException(message.FaMessage, 0);
                    }

                    if (getAccountInfoLightInputRequest.ResultData?.AccountStatus?.Code != null)
                    {
                        if (getAccountInfoLightInputRequest.ResultData.AccountStatus.Code == 9)
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.AccountFrozen);
                    }
                }

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.SetExtraValue(MediatorConst.PersonCode, inputRequest.PersonCode);
                var successResult = await GenerateAccountInfo(dispatcherMessage, requestManager, logger, getAccountInfoLightInputRequest, inputRequest, isBlock, isUnBlock);

                if (dispatcherMessage.MediatorIndex != currentMediatorIndex)
                    return;

                if (string.IsNullOrWhiteSpace(successResult))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue(MediatorConst.SuccessResult, successResult);

                //TODO: in tooye step aval check shode

                //var depositNumberOrIBAN = dispatcherMessage.GetExtraValue<string>(MediatorConst.DepositNumberOrIBAN);
                //if (string.IsNullOrWhiteSpace(depositNumberOrIBAN))
                //{
                //    logger.MediatorInFlowData($"DepositNumberOrIBAN Empty AhkamCode:0");
                //    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
                //}

                if (isUnBlock)
                {
                    var outputRequest = await CreateUnblockReq(dispatcherMessage, logger, requestManager, inputRequest);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.UnBlockAmountForSiagh}", outputRequest.ToSafeJson());
                }
                else if (isBlock)
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BlockAmountForSiagh}", CreateBlockReq(dispatcherMessage, inputRequest).ToSafeJson());
                
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(MediatorConst.AccountInquiryException, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private static async Task<string> GenerateAccountInfo(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, GetAccountInfoLightInputRequest getaccountInfoLightInput, InputRequest inputRequest, bool isBlock, bool isUnBlock)
        {
            var successResult = string.Empty;
            if (getaccountInfoLightInput.IsSuccess)
            {
                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.ActiveAvailableAmountForBlock, out var isActive) && isActive.ToSafeBool() && getaccountInfoLightInput.ResultData != null)
                    getaccountInfoLightInput.ResultData.AvailableAmount = string.IsNullOrWhiteSpace(getaccountInfoLightInput.ResultData.AvailableAmountForBlock) ? null : (decimal?)getaccountInfoLightInput.ResultData.AvailableAmountForBlock.ToSafeDecimal(); //dispatcherMessage.GetExtraValue<decimal?>("MEDIATOR.AHKAM.GETACCOUNTINFO-AVAILABLEAMOUNTFORBLOCK");

                successResult = await GenerateSuccessAccountInfo(dispatcherMessage, requestManager, logger, getaccountInfoLightInput, inputRequest, isBlock, isUnBlock);
            }
            else
                await ManageUnsuccessAccountInfoResult(dispatcherMessage, requestManager, getaccountInfoLightInput);


            return successResult;
        }

        private static async Task<string> GenerateSuccessAccountInfo(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, GetAccountInfoLightInputRequest getaccountInfoLightInput, InputRequest inputRequest, bool isBlock, bool isUnBlock)
        {
            var successResult = string.Empty;

            RemoveSepahMediator(dispatcherMessage);
            var accountOwnershipType = getaccountInfoLightInput?.ResultData?.AccountOwnershipType;

            if (accountOwnershipType is null)
            {
                logger.LogWarning("accountInfoLightRes AccountOwnershipType is null");
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.UnknownError);
            }

            await inputRequest.Validate(requestManager, accountOwnershipType);

            if (!getaccountInfoLightInput.ResultData.IsRial.ToSafeBool())
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.CurrencyAccount);

            var customers = getaccountInfoLightInput.ResultData.CustomerList;
            var managePerson = ManagePerson(inputRequest, customers);
            var hasPerson = managePerson.hasPerson;
            if (hasPerson)
            {
                bool isActive = CheckIsActive(inputRequest.PersonType, managePerson.customer);
                if (isActive)
                {
                    var resultByActive = CreateResultByIsActive(dispatcherMessage, getaccountInfoLightInput, inputRequest.IsReal);
                    successResult = resultByActive.ToJson();
                }
                else
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.DeclaredPersonIdIsInactive, (int)AhkamRsCodeType.UnknownError);
            }
            else
            {
                if (isBlock || isUnBlock || getaccountInfoLightInput.ResultData.AccountStatus.Code != (int)AccountStatusType.ClosedBy21Rule)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.DepositOwnerDoeNotMatchWithDepositNumber);
            }

            if (!isBlock && !isUnBlock)
            {
                if (getaccountInfoLightInput.ResultData.AccountStatus is null)
                {
                    logger.LogWarning("getaccountInfoLightAccountStatus is null.");
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.UnknownError);
                }

                if (getaccountInfoLightInput.ResultData.AccountStatus.Code == (int)AccountStatusType.ClosedBy21Rule)
                    successResult = CreateSuccessModel(getaccountInfoLightInput).ToJson();
            }

            if (isBlock)
                await CheckAccountAvailableAmount(requestManager, inputRequest, getaccountInfoLightInput);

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

        private static async Task ManageUnsuccessAccountInfoResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, GetAccountInfoLightInputRequest getaccountInfoLightInput)
        {
            var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
            if (isSepahBank && (getaccountInfoLightInput?.RsCode == (int)RsCodeType.InvalidDepositNumber || getaccountInfoLightInput?.RsCode == (int)RsCodeType.InvalidIbanNumber))
            {
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                dispatcherMessage.IsPreMediationStep = true;
                return;
            }

            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-AccountInquiryResult-MappedESBCodesToAhkam", out string rsCodeMappings))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", MapToAhkam(getaccountInfoLightInput.RsCode, rsCodeMappings));
            else
                throw new MediatorException(getaccountInfoLightInput?.Message, (int)AhkamRsCodeType.UnknownError);
        }

        private static AccountInquiryResponse CreateResultByIsActive(DispatcherMessage dispatcherMessage, GetAccountInfoLightInputRequest getaccountInfoLightInput, bool? isReal)
        {
            AccountInquiryResponse successResult;
            if (!isReal.GetValueOrDefault())
            {
                var personCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.PersonCode);
                successResult = AccountInquiryResponse.CreateNotRealResponse(personCode);
            }
            else
            {
                var accountInquiryResponse = CreateSuccessModel(getaccountInfoLightInput);
                successResult = accountInquiryResponse;
            }
            return successResult;
        }

        private static (bool hasPerson, Customer customer) ManagePerson(InputRequest inputRequest, List<Customer> customerList)
        {
            bool hasPerson = false;
            var customer = new Customer();
            var personType = inputRequest.PersonType;

            if (personType == PersonTypes.RealPerson)
                hasPerson = customerList.Any(c => c.CustomerType == CustomerType.RealCustomer && c.NationalCode == inputRequest.PersonCode);

            if (personType == PersonTypes.LegalPerson)
            {
                customer = customerList.FirstOrDefault(c => c.CustomerType == CustomerType.LegalCustomer && c.NationalId == inputRequest.PersonCode);
                hasPerson = customer != null;
            }
            if (personType == PersonTypes.ForeignPerson || personType == PersonTypes.ForeignLegalPerson)
            {
                var personCode = inputRequest.PersonCode.ToSafeLong();
                customer = customerList.FirstOrDefault(c => (c.CustomerType == CustomerType.ForeignLegalCustomer || c.CustomerType == CustomerType.ForeignRealCustomer)
                && (c.UniversalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode));

                hasPerson = customer != null;
            }
            return (hasPerson, customer);
        }

        private static bool CheckIsActive(PersonTypes personType, Customer customer)
        {
            bool isActive = true;
            if (customer != null)
            {
                if (personType == PersonTypes.LegalPerson)
                    isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString() || customer.State == "true";

                if (personType == PersonTypes.ForeignPerson || personType == PersonTypes.ForeignLegalPerson)
                    if (customer.CustomerType == CustomerType.ForeignLegalCustomer)
                        isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString() || customer.State == "true";
            }
            return isActive;
        }

        private static AccountInquiryResponse CreateSuccessModel(GetAccountInfoLightInputRequest getaccountInfoLightInput)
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

        private static async Task CheckAccountAvailableAmount(IRequestManager requestManager, InputRequest requestItem, GetAccountInfoLightInputRequest getaccountInfoLightInput)
        {
            if (getaccountInfoLightInput.ResultData.AvailableAmount == 0 || requestItem.BlockAmount > getaccountInfoLightInput.ResultData.AvailableAmount)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.NoAvailableAmountForWithraw);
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

        private static async Task<OutputRequest> CreateUnblockReq(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, InputRequest inputRequest)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountUnBlockOrder-LetterCause");
            var blockedAmount = dispatcherMessage.GetExtraValue<decimal?>("AhkamBlockedTrxAmountOrder");
            var transactionId = $"{inputRequest.Organization}/{inputRequest.AccountNumber}/{inputRequest.BlockLetterNumber}/Unblock";
            var unBlockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, transactionId)).TrxId;

            var getTran = await dispatcherMessage.GetTransactionIdVer02(unBlockTrxId);

            if (!getTran.IsSuccess)
            {
                logger.MediatorInFlowData($"UnblockTrx {unBlockTrxId} {(getTran.Response?.State == null ? "CheckBts" : string.Empty)}");
                var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKeyUnblockValue");

                if (!string.IsNullOrWhiteSpace(redisKey) && getTran.Response?.State == TransactionState.InProgress)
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

        private static OutputRequest CreateBlockReq(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var letterCause = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterCause");
            var letterTitle = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-LetterTitle");
            var haspassword = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Haspassword");
            var password = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-Password");
            var swiftCode = dispatcherMessage.GetValStaticOrApiOption("Ex-AccountBlockOrder-SwiftCode");
            var letterContext = inputRequest.Description + $"Organization {inputRequest.Organization}";
            var deadlineDate = inputRequest.DueDate;
            var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

            var outputRequest = OutputRequestBlock.Create(
                 inputRequest,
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
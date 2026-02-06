using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Enums;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Results;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var currentMediatorIndex = dispatcherMessage.MediatorIndex;
                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");
                if (isBlock || isUnBlock)
                {
                    if (!dispatcherMessage.IsSuccessStatusCode)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        throw new MediatorException(message.FaMessage, 0);
                    }

                    var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");
                    if (!string.IsNullOrEmpty(accountStatusCode))
                    {
                        if (accountStatusCode == "9")
                            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.AccountFrozen);
                    }
                }

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                var successResult = await GenerateAccountInfo(dispatcherMessage, requestManager, accountInfoResponse, inputRequest, isBlock, isUnBlock);

                if (dispatcherMessage.MediatorIndex != currentMediatorIndex)
                    return;

                if (string.IsNullOrWhiteSpace(successResult))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = InquiryResultConsts.JsonContentType;
                dispatcherMessage.SetExtraValue($"{InquiryResultConsts.Response}-{dispatcherMessage.GetMediatorName()}", successResult);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(InquiryResultConsts.AccountInquiryException, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private async Task<string> GenerateAccountInfo(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string accountInfoResponse, InputRequest inputRequest, bool isBlock, bool isUnBlock)
        {
            var successResult = string.Empty;
            if (string.IsNullOrEmpty(accountInfoResponse))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
            else
            {
                var getaccountInfoResult = accountInfoResponse?.JsonDeserialize<GetAccountInfoResult>();
                if (getaccountInfoResult.IsSuccess)
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue(InquiryResultConsts.ActiveAvailableAmountForBlock, out var isActive) && isActive.ToSafeBool() && getaccountInfoResult?.ResultData != null)
                        getaccountInfoResult.ResultData.AvailableAmount = dispatcherMessage.GetExtraValue<decimal?>("MEDIATOR.AHKAM.GETACCOUNTINFO-AVAILABLEAMOUNTFORBLOCK");
                    successResult = await GenerateSuccessAccountInfo(dispatcherMessage, requestManager, getaccountInfoResult, inputRequest, isBlock, isUnBlock);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.IN.AHKAM.SEARCHBLOCKANDUNBLOCK.RESULT", getaccountInfoResult?.ResultData.AccountNum);
                }
                else
                    await ManageUnsuccessAccountInfoResult(dispatcherMessage, requestManager, getaccountInfoResult);
            }

            return successResult;
        }

        private async Task<string> GenerateSuccessAccountInfo(DispatcherMessage dispatcherMessage, IRequestManager requestManager, GetAccountInfoResult getaccountInfoResult, InputRequest inputRequest, bool isBlock, bool isUnBlock)
        {
            var successResult = string.Empty;

            RemoveSepahMediator(dispatcherMessage);

            await inputRequest.Validate(requestManager, getaccountInfoResult);

            var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");
            if (!isRial)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.CurrencyAccount);


            var customers = getaccountInfoResult.ResultData.CustomerList;
            var managePerson = ManagePerson(inputRequest, customers);
            var hasPerson = managePerson.hasPerson;
            if (hasPerson)
            {
                //bool isActive = CheckIsActive(inputRequest.PersonType, managePerson.customer);
                //if (isActive)
                //{
                var resultByActive = CreateResultByIsActive(dispatcherMessage, getaccountInfoResult, inputRequest.IsReal);
                successResult = resultByActive.ToJson();
                //}
                //else
                //    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.DeclaredPersonIdIsInactive, (int)AhkamRsCodeType.UnknownError);
            }
            else
            {
                if (isBlock || isUnBlock || getaccountInfoResult.ResultData.AccountStatus.Code != (int)AccountStatusType.ClosedBy21Rule)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.DepositOwnerDoeNotMatchWithDepositNumber);
            }

            if (!isBlock && !isUnBlock)
            {
                if (getaccountInfoResult.ResultData.AccountStatus.Code == (int)AccountStatusType.ClosedBy21Rule)
                {
                    var accountInquiryResponse = CreateSuccessModel(getaccountInfoResult);
                    successResult = accountInquiryResponse.ToJson();
                }
            }

            if (isBlock)
                await CheckAccountAvailableAmount(requestManager, inputRequest, getaccountInfoResult);

            if (!inputRequest.IsReal && (isBlock || isUnBlock))
                SetSuccessBlockUnblockResult(dispatcherMessage);

            return successResult;
        }

        private void RemoveSepahMediator(DispatcherMessage dispatcherMessage)
        {
            var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
            if (index != -1)
                dispatcherMessage.MediatorNamespaces.RemoveAt(index);
        }

        private async Task ManageUnsuccessAccountInfoResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, GetAccountInfoResult getAccountInfoResult)
        {
            var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
            if (isSepahBank && (getAccountInfoResult.RsCode == (int)RsCodeType.InvalidDepositNumber || getAccountInfoResult.RsCode == (int)RsCodeType.InvalidIbanNumber))
            {
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                dispatcherMessage.IsPreMediationStep = true;
                return;
            }

            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-AccountInquiryResult-MappedESBCodesToAhkam", out string rsCodeMappings))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", MapToAhkam(getAccountInfoResult.RsCode, rsCodeMappings));
            else
                throw new MediatorException(getAccountInfoResult.Message, (int)AhkamRsCodeType.UnknownError);
        }

        private AccountInquiryResponse CreateResultByIsActive(DispatcherMessage dispatcherMessage, GetAccountInfoResult accountInfoResult, bool isReal)
        {
            AccountInquiryResponse successResult;
            if (!isReal)
            {
                var personCode = dispatcherMessage.GetExtraValue<string>("PersonCode");
                successResult = AccountInquiryResponse.CreateNotRealResponse(personCode);
            }
            else
            {
                var accountInquiryResponse = CreateSuccessModel(accountInfoResult);
                successResult = accountInquiryResponse;
            }
            return successResult;
        }

        private (bool hasPerson, Customer customer) ManagePerson(InputRequest inputRequest, List<Customer> customerList)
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

        private bool CheckIsActive(PersonTypes personType, Customer customer)
        {
            bool isActive = true;
            if (customer != null)
            {
                if (personType == PersonTypes.LegalPerson)
                    isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString();

                if (personType == PersonTypes.ForeignPerson || personType == PersonTypes.ForeignLegalPerson)
                    if (customer.CustomerType == CustomerType.ForeignLegalCustomer)
                        isActive = customer.State == "فعال" || customer.State == "معتبر" || string.IsNullOrEmpty(customer.State) || customer.State == ((int)AccountStatusType.Active).ToString();
            }
            return isActive;
        }

        private AccountInquiryResponse CreateSuccessModel(GetAccountInfoResult result)
        {
            var personList = GetPersonList(result.ResultData);
            return AccountInquiryResponse.Create(result, personList);
        }

        private List<Person> GetPersonList(ResultData resultData)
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

        private async Task CheckAccountAvailableAmount(IRequestManager requestManager, InputRequest requestItem, GetAccountInfoResult getaccountInfoResponse)
        {
            if (getaccountInfoResponse.ResultData.AvailableAmount == 0 ||
                requestItem.BlockAmount > getaccountInfoResponse.ResultData.AvailableAmount)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.NoAvailableAmountForWithraw);
        }

        private void SetSuccessBlockUnblockResult(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointResponse = string.Empty;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", "AccountInquiryNotRealRequest");
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count - 1;
            return;
        }

        private int MapToAhkam(int rsCode, string esbAndAhkamCodes)
        {
            if (string.IsNullOrEmpty(esbAndAhkamCodes)) return 0;

            var mappings = esbAndAhkamCodes
                            .SplitString(",").Select(c => c.SplitString(":"))
                            .ToDictionary(d => d[0].ToSafeInt(), d => d[1].ToSafeInt());

            mappings.TryGetValue(rsCode, out int ahkamCode);

            return ahkamCode;
        }

        #endregion
    }
}
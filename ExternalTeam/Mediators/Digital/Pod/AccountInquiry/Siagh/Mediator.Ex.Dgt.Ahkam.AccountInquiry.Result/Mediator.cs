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
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Shared;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Helpers;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var currentMediatorIndex = dispatcherMessage.MediatorIndex;
                InputRequest inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var inquiryPodDeposit = dispatcherMessage.GetExtraValue<string>($"{PodAccountInquiryResultConsts.Response}-{PodAccountInquiryResultConsts.DigitalMediatorName}");

                if (string.IsNullOrWhiteSpace(inquiryPodDeposit))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);
                var inquiryPodDepositResponse = inquiryPodDeposit?.JsonDeserialize<InquiryPodDepositResponse>();

                var isBlock = dispatcherMessage.GetExtraValue<bool>("IsBlock");
                var isUnBlock = dispatcherMessage.GetExtraValue<bool>("IsUnBlock");

                if (isBlock || isUnBlock)
                {
                    if (!dispatcherMessage.IsSuccessStatusCode)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        throw new MediatorException(message.FaMessage, 0);
                    }

                }

                string result = string.Empty;
                if (inquiryPodDepositResponse.IsSuccess)
                    result = await GenerateSuccessResult(dispatcherMessage, requestManager, inputRequest, inquiryPodDepositResponse, isBlock, isUnBlock);
                else
                    await GenerateUnsuccessResult(dispatcherMessage, requestManager, inquiryPodDepositResponse);

                if (string.IsNullOrWhiteSpace(result))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.UnknownError, (int)AhkamRsCodeType.UnknownError);

                if (isBlock || isUnBlock)
                {
                    if (dispatcherMessage.MediatorIndex != currentMediatorIndex)
                        return;

                    CreateBlockUnBlockRequest(dispatcherMessage, inputRequest);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = result;
                    dispatcherMessage.SetExtraValue($"{PodAccountInquiryResultConsts.Request}-{PodAccountInquiryResultConsts.CalculateResultMediator}", result);
                }

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = PodAccountInquiryResultConsts.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }

        #region PRIVATE METHODS
        private async Task GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InquiryPodDepositResponse podResponse)
        {
            var podDgtRsCodes = dispatcherMessage.ApiOptions[PodAccountInquiryResultConsts.ExPodDgtRsCodes];
            if (podDgtRsCodes.Contains(podResponse.RsCode.ToSafeString()))
            {
                var podDgtRsCodeList = podDgtRsCodes.Split(",").ToList();
                if (podDgtRsCodeList.Select(x => x.Split(':')[0]).Contains(podResponse.RsCode.ToSafeString()))
                {
                    foreach (var rscode in podDgtRsCodeList)
                    {
                        var codeItems = rscode.Split(':');
                        if (podResponse.RsCode == codeItems[0].ToSafeInt())
                        {
                            if (codeItems[1].Contains('*'))
                            {
                                var esbRsCodes = codeItems[1].Split('*');
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, esbRsCodes[1].ToSafeInt(), esbRsCodes[0].ToSafeInt());
                            }
                            else if (codeItems[1] == "0")
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);

                            else
                                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, PodAccountInquiryResultConsts.SourceName, codeItems[1].ToSafeInt());
                        }
                    }
                }
                else
                    throw new MediatorException(podResponse.Message, (int)AhkamRsCodeType.UnknownError);
            }
            else
                throw new MediatorException(podResponse.Message, (int)AhkamRsCodeType.UnknownError);
        }
        private async Task<string> GenerateSuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest inputRequest, InquiryPodDepositResponse podDepositResponse, bool isBlock, bool isUnBlock)
        {
            var response = podDepositResponse?.ResultData?.Result;
            var successResult = string.Empty;

            if (isBlock || isUnBlock)
            {
                if (!string.IsNullOrEmpty(response.AccountState))
                {
                    if (response.AccountState == "9")
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.AccountFrozen);
                }
            }

            await inputRequest.Validate(requestManager, response);

            if (response.CurrencyCode.ToUpper() != CurrencyType.IRR.ToString())
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, PodAccountInquiryResultConsts.SourceName, (int)AhkamRsCodeType.CurrencyAccount);
            var (hasPerson, isActive) = ManagePerson(inputRequest, response);
            if (hasPerson)
            {
                if (isActive)
                {
                    var resultByActive = CreateResultByIsActive(response, inputRequest.IsReal, inputRequest.PersonCode);
                    successResult = resultByActive.ToJson();
                    //return successResult;
                }
                else
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.DeclaredPersonIdIsInactive, (int)AhkamRsCodeType.UnknownError);
            }
            else
            {
                if (isBlock || isUnBlock || podDepositResponse?.ResultData?.Result?.AccountState != ((int)AccountState.ClosedBy21Rule).ToString())
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, PodAccountInquiryResultConsts.SourceName, (int)AhkamRsCodeType.DepositOwnerDoeNotMatchWithDepositNumber);
            }

            if (!isBlock && !isUnBlock)
            {
                if (podDepositResponse?.ResultData?.Result?.AccountState == ((int)AccountState.ClosedBy21Rule).ToString())
                {
                    var accountInquiryResponse = CreateSuccessModel(response);
                    successResult = accountInquiryResponse.ToJson();
                    //return successResult;
                }
            }

            if (isBlock)
                await CheckAccountAvailableAmount(requestManager, inputRequest, podDepositResponse);

            if (!inputRequest.IsReal && (isBlock || isUnBlock))
                SetSuccessBlockUnblockResult(dispatcherMessage);

            return successResult;
        }
        private AccountInquiryResponse CreateResultByIsActive(PodResultInquiryPodDeposit podResponse, bool isReal, string personCode)
        {
            var successResult = isReal ?
                CreateSuccessModel(podResponse) :
                AccountInquiryResponse.CreateNotRealResponse(personCode);
            return successResult;
        }
        private AccountInquiryResponse CreateSuccessModel(PodResultInquiryPodDeposit podResponse)
        {
            var personList = GetPersonList(podResponse.Owners);
            var accountInquiryResponse = AccountInquiryResponse.Create(podResponse, personList);
            return accountInquiryResponse;
        }
        private List<Person> GetPersonList(List<PodResultOwner> owners)
        {
            var personList = new List<Person>();
            if (owners != null && owners.Any())
                personList.AddRange(owners.Select(owner => Person.Create(owner)).ToList());
            return personList ?? null;
        }
        private (bool hasPerson, bool isActive) ManagePerson(InputRequest inputRequest, PodResultInquiryPodDeposit podResponse)
        {
            bool hasPerson = false;
            var owners = new List<PodResultOwner>();
            var owner = new PodResultOwner();
            var personType = inputRequest.PersonType.ToSafeInt();
            bool isActive = true;
            switch (personType)
            {
                case (int)PersonType.RealPerson:
                    hasPerson = podResponse.Owners.Any(c => c.PersonType == (int)PersonType.RealPerson && c.PersonCode == inputRequest.PersonCode);
                    break;
                case (int)PersonType.LegalPerson:
                    owner = podResponse.Owners.FirstOrDefault(c => c.PersonType == (int)PersonType.LegalPerson && c.PersonCode == inputRequest.PersonCode);
                    hasPerson = owner != null;
                    if (hasPerson)
                        isActive = owner.State == PodAccountInquiryResultConsts.Active || string.IsNullOrEmpty(owner.State);
                    break;
                case (int)PersonType.ForeignPerson:
                case (int)PersonType.ForeignLegalPerson:
                    var personCode = inputRequest.PersonCode.ToSafeInt();
                    owner = podResponse.Owners.FirstOrDefault(c => (c.PersonType == (int)PersonType.ForeignPerson || c.PersonType == (int)PersonType.ForeignLegalPerson) && (c.PersonCode.ToSafeInt() == personCode));
                    hasPerson = owner != null;
                    if (hasPerson)
                        if (owner.PersonType.ToSafeInt() == (int)PersonType.ForeignLegalPerson)
                            isActive = owner.State == PodAccountInquiryResultConsts.Active || string.IsNullOrEmpty(owner.State);
                    break;
                default:
                    hasPerson = false;
                    break;
            }
            return (hasPerson, isActive);
        }

        private async Task CheckAccountAvailableAmount(IRequestManager requestManager, InputRequest requestItem, InquiryPodDepositResponse inquiryPodDepositResponse)
        {
            if (inquiryPodDepositResponse.ResultData?.Result.WithdrawableAmount == 0 ||
                requestItem.BlockAmount > inquiryPodDepositResponse.ResultData?.Result.WithdrawableAmount)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.NoAvailableAmountForWithraw);
        }

        private void SetSuccessBlockUnblockResult(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointResponse = string.Empty;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", dispatcherMessage.EndPointResponse);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count - 1;
            return;
        }

        private static void CreateBlockUnBlockRequest(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var offset = dispatcherMessage.ApiOptions["SiaghPodGetBlockInfoOffset"];
            var size = dispatcherMessage.ApiOptions["SiaghPodGetBlockInfoSize"];
            var outputRequest = OutputRequest.Create(inputRequest, offset, size);
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.GETBLOCKINFO", outputRequest.ToSafeJson());
        }

        #endregion
    }
}
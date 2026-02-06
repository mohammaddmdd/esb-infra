using Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Enums;
using Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Models;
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

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    throw new MediatorException(message.FaMessage, 0);
                }

                var getAccountInfo = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                if (string.IsNullOrEmpty(getAccountInfo))
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    throw new MediatorException(message.FaMessage, 0);
                }

                var getaccountInfoResponse = getAccountInfo.JsonDeserialize<GetAccountInfoResponse>();

                await CheckAccountInfoResult(dispatcherMessage, requestManager, getaccountInfoResponse);

                var request = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                var requestItem = request.JsonDeserialize<InputRequest>();

                await CheckPersonTypeMatchesWithAccountOwnershipType(requestManager, getaccountInfoResponse.ResultData?.AccountOwnershipType?.Code, requestItem.PersonType.Value);

                var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");
                if (!string.IsNullOrEmpty(accountStatusCode))
                {
                    if (accountStatusCode == "9")
                    {
                        throw new MediatorException("حساب بسته است.", 13);
                    }
                }

                var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");

                await ValidateAccount(requestManager, requestItem, getaccountInfoResponse, isRial);

                await CheckAccountAvailableAmount(dispatcherMessage, requestManager, requestItem, getaccountInfoResponse);

                var depositNumber = getaccountInfoResponse?.ResultData.AccountNum;

                var outputRequest = OutputRequest.Create(requestItem, depositNumber);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.IN.AHKAM.SEARCHBLOCKANDUNBLOCK.BLOCK.RESULT", outputRequest.ToSafeJson());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }

        #region PrivateMethods

        private async Task ValidateAccount(IRequestManager requestManager, InputRequest requestItem, GetAccountInfoResponse accountInfo, bool isRial)
        {
            var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "7");

            if (!isRial)
                throw new MediatorException("حساب ارزی است", 12);


            if (string.IsNullOrEmpty(requestItem.PersonCode) || requestItem.PersonCode.Any(char.IsLetter)
            || (requestItem.PersonCode.Length != 10 && requestItem.PersonType == (int)PersonTypes.RealPerson)
            || (requestItem.PersonCode.Length != 11 && requestItem.PersonType == (int)PersonTypes.LegalPerson)
            || (requestItem.PersonCode.Length != 13 && requestItem.PersonType == (int)PersonTypes.ForeignPerson)
            || (requestItem.PersonCode.Length != 13 && requestItem.PersonType == (int)PersonTypes.ForeignLegalPerson))
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 6);
            }

            if (accountInfo.ResultData.AvailableAmount == 0)
                throw new MediatorException("مانده قابل برداشت جهت انسداد وجود ندارد.", 15);

            Customerlist customer = null;

            switch (requestItem.PersonType)
            {
                case 1:
                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => x.CustomerType == "RealCustomer" && x.NationalCode == requestItem.PersonCode);
                    if (customer != null)
                        return;
                    break;
                case 2:
                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => x.CustomerType == "LegalCustomer" && x.NationalId == requestItem.PersonCode);
                    if (customer != null)
                    {
                        if (!string.IsNullOrEmpty(customer.State) && customer.State != "فعال" && customer.State != "معتبر" && customer.State != "1")
                            throw new MediatorException("شناسه فرد وارد شده فعال نمیباشد.", 0);
                        else
                            return;
                    }
                    break;
                case 3:
                case 4:
                    var personCode = requestItem.PersonCode.ToSafeLong();

                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => (x.CustomerType == "ForeignLegalCustomer" || x.CustomerType == "ForeignRealCustomer") &&
                                        (x.NationalId.ToSafeLong() == personCode || x.NationalCode.ToSafeLong() == personCode || x.UniversalId.ToSafeLong() == personCode));
                    if (customer != null)
                    {
                        if (customer.CustomerType == "ForeignLegalCustomer" && !string.IsNullOrEmpty(customer.State) && customer.State != "فعال" && customer.State != "معتبر" && customer.State != "1")
                            throw new MediatorException("شناسه فرد وارد شده فعال نمیباشد.", 0);
                        else
                            return;
                    }
                    break;
                default:
                    break;
            }

            throw new MediatorException(message.FaMessage, 7);
        }

        private async Task CheckPersonTypeMatchesWithAccountOwnershipType(IRequestManager requestManager, int? accountOwnershipType, int personType)
        {
            var isMatch = accountOwnershipType != null && accountOwnershipType == personType;
            if (!isMatch)
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 19);
            }
        }

        private async Task CheckAccountInfoResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, GetAccountInfoResponse getaccountInfoResponse)
        {
            if (!getaccountInfoResponse.IsSuccess)
            {
                var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
                if (isSepahBank && (getaccountInfoResponse.RsCode == 1079 || getaccountInfoResponse.RsCode == 1128))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                if (getaccountInfoResponse.RsCode == 1128)
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 4);
                }
                else
                {
                    throw new MediatorException(getaccountInfoResponse.Message, 0);
                }
            }
            else
            {
                var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                if (index != -1)
                    dispatcherMessage.MediatorNamespaces.RemoveAt(index);
            }
        }

        private async Task CheckAccountAvailableAmount(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest requestItem, GetAccountInfoResponse getaccountInfoResponse)
        {
            if (!requestItem.IsReal.Value)
            {
                if (requestItem.BlockAmounts > getaccountInfoResponse.ResultData?.AvailableAmount)
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 15);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = string.Empty;
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count - 1;
                    return;
                }
            }

            var blockAmount = requestItem.BlockAmounts;
            if (blockAmount > getaccountInfoResponse.ResultData.AvailableAmount)
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 15);
            }
        }

        #endregion
    }
}

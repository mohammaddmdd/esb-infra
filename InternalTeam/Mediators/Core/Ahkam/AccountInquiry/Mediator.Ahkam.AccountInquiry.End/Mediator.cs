using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ahkam.AccountInquiry.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = "application/json";
                var inquiryResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");

                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (string.IsNullOrEmpty(inquiryResponse))
                {
                    if (!string.IsNullOrEmpty(accountStatusCode))
                    {
                        if (accountStatusCode == "9")
                        {
                            var esbfakeResult = new EsbResultModel { ResultData = new ResultData() { AccountStatus = new AccountStatus() } };
                            esbfakeResult.ResultData.AccountStatus.Description = "حذفی";
                            dispatcherMessage.EndPointResponse = MapToCBISuccessModel(esbfakeResult);
                            return;
                        }
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, "خطا در پردازش تراکنش بانکی.", 0);
                        return;
                    }
                }

                var getaccountInfoResult = inquiryResponse.JsonDeserialize<EsbResultModel>();
                if (getaccountInfoResult.IsSuccess)
                {
                    var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                    if (index != -1)
                        dispatcherMessage.MediatorNamespaces.RemoveAt(index);

                    if (!IsPersonTypeMatchesWithAccountOwnershipType(getaccountInfoResult.ResultData.AccountOwnershipType.Code.GetValueOrDefault(), (int)request.PersonType))
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "19");
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, message.FaMessage, 19);
                        return;
                    }

                    var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");
                    if (!isRial)
                    {
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, "حساب ارزی است", 12);
                        return;
                    }

                    if (string.IsNullOrEmpty(request.PersonCode) || request.PersonCode.Any(char.IsLetter)
                     || (request.PersonCode.Length != 10 && request.PersonType == PersonTypes.RealPerson)
                     || (request.PersonCode.Length != 11 && request.PersonType == PersonTypes.LegalPerson)
                     || (request.PersonCode.Length != 13 && request.PersonType == PersonTypes.ForeignPerson)
                     || (request.PersonCode.Length != 13 && request.PersonType == PersonTypes.ForeignLegalPerson))
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "6");
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, message.FaMessage, 6);
                        return;
                    }

                    bool hasPerson;
                    bool isActive = true;
                    switch (request.PersonType)
                    {
                        case PersonTypes.RealPerson:
                            hasPerson = getaccountInfoResult.ResultData.CustomerList.Any(c => c.CustomerType == CustomerType.RealCustomer && c.NationalCode == request.PersonCode);
                            break;
                        case PersonTypes.LegalPerson:
                            var result = getaccountInfoResult.ResultData.CustomerList.FirstOrDefault(c => c.CustomerType == CustomerType.LegalCustomer && c.NationalId == request.PersonCode);
                            hasPerson = result != null ? true : false;
                            if (hasPerson)
                                isActive = result.State == "فعال" || result.State == "معتبر" || result.State == "1" || string.IsNullOrEmpty(result.State);
                            break;
                        case PersonTypes.ForeignPerson:
                        case PersonTypes.ForeignLegalPerson:
                            var personCode = request.PersonCode.ToSafeLong();
                            result = getaccountInfoResult.ResultData.CustomerList.FirstOrDefault(c => (c.CustomerType == CustomerType.ForeignLegalCustomer || c.CustomerType == CustomerType.ForeignRealCustomer)
                           && (c.UniversalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode));

                            hasPerson = result != null ? true : false;
                            if (hasPerson)
                                if (result.CustomerType == CustomerType.ForeignLegalCustomer)
                                    isActive = result.State == "فعال" || result.State == "معتبر" || result.State == "1" || string.IsNullOrEmpty(result.State);
                            break;
                        default:
                            hasPerson = false;
                            break;
                    }
                    if (hasPerson)
                    {
                        if (isActive)
                        {
                            if (!request.IsReal)
                            {
                                dispatcherMessage.EndPointResponse = new AccountInquiryResponse
                                {
                                    TotalBalance = 54676888,
                                    AvailableBalance = 54676888,
                                    AccountStatus = 1,
                                    Persons = new List<Person>() {
                                        new Person { PersonType = 1 , PersonCode = dispatcherMessage.GetExtraValue<string>("PersonCode") , FirstName = "شيوا", LastName = "طالب زاده", OwnerPercent = 30 }
                                        , new Person { PersonType = 1 , PersonCode = "54676888" , FirstName = "علی", LastName = "فاطمی", OwnerPercent = 70}
                                    }

                                }.ToJson();

                            }
                            else
                            {
                                dispatcherMessage.EndPointResponse = MapToCBISuccessModel(getaccountInfoResult);
                                return;
                            }
                        }
                        else
                        {
                            dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, "شناسه فرد اعلام شده غیرفعال می باشد.", 0);
                            return;
                        }
                    }
                    else
                    {
                        if (getaccountInfoResult.ResultData.AccountStatus.Code != 9)
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "7");
                            dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, message.FaMessage, 7);
                            return;
                        }
                    }

                    if (getaccountInfoResult.ResultData.AccountStatus.Code == 9)
                    {
                        dispatcherMessage.EndPointResponse = MapToCBISuccessModel(getaccountInfoResult);
                        return;
                    }
                }
                else
                {
                    var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
                    if (isSepahBank && (getaccountInfoResult.RsCode == 1079 || getaccountInfoResult.RsCode == 1128))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    if (getaccountInfoResult.RsCode == 1128)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "4");
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, message.FaMessage, 4);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, getaccountInfoResult.Message, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("AccountInquiryExcp", ex);
                dispatcherMessage.EndPointResponse = MapToCBIFailedModel(dispatcherMessage, "خطا در پردازش تراکنش بانکی.", 0);
                return;
            }
        }
        private bool IsPersonTypeMatchesWithAccountOwnershipType(int accountOwnershipTypeCode, int personType)
        {
            return accountOwnershipTypeCode == personType;
        }
        private string MapToCBISuccessModel(EsbResultModel esbResult)
        {

            var response = new AccountInquiryResponse
            {

                TotalBalance = esbResult.ResultData.ActualAmount ?? 0,
                AvailableBalance = esbResult.ResultData.AvailableAmount ?? 0,
                AccountStatus = MapAccountStatus(esbResult.ResultData.AccountStatus.Description)
            };
            if (esbResult.ResultData.CustomerList != null)
            {
                response.Persons = new List<Person>();
                response.Persons.AddRange(esbResult
                .ResultData.CustomerList?.Select(r =>
                new Person
                {
                    FirstName = r.FirstName ?? "",
                    LastName = r.LastName ?? r.NameDescPe ?? r.Name ?? "",
                    PersonType = MapPersonType(r),
                    PersonCode = MapPersonCode(r),
                    OwnerPercent = esbResult.ResultData.CustomerPortions?.FirstOrDefault(portion => portion.CustomerNumber == r.Cid)?.Portion ?? 0
                }).ToList());
            }
            return response.ToJson();
        }
        private string MapToCBIFailedModel(DispatcherMessage dispatcherMessage, string message, int code)
        {
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            return new
            {
                ErrorCode = code,
                ErrorMessage = message
            }.ToJson();
        }
        private int MapAccountStatus(string statusName)
        {
            switch (statusName)
            {
                case "فعال":
                    return 1;
                case "راکد":
                    return 2;
                case "مسدود":
                    return 3;
                case "توقیف":
                    return 4;
                case "فعال- مسدود":
                    return 5;
                case "فعال-توقیف":
                    return 6;
                case "راکد-مسدود":
                    return 7;
                case "راکد-توقیف":
                    return 8;
                case "بسته شده به موجب ماده 21 قانون چک":
                    return 9;
                case "بسته شده به موجب سایر دلایل":
                case "حذفی":
                    return 10;
                default:
                    return 0;
            }
        }
        private int MapPersonType(Customer customer)
        {
            int result = 0;
            switch (customer.CustomerType)
            {
                case CustomerType.LegalCustomer:
                    result = 2;
                    break;
                case CustomerType.RealCustomer:
                    result = 1;
                    break;
                case CustomerType.ForeignLegalCustomer:
                    result = 3;
                    break;
                case CustomerType.ForeignRealCustomer:
                    result = 3;
                    break;
            }
            return result;
        }

        private string MapPersonCode(Customer customer)
        {
            switch (customer.CustomerType)
            {
                case CustomerType.LegalCustomer:
                case CustomerType.ForeignLegalCustomer:
                    return customer.NationalId;
                case CustomerType.RealCustomer:
                case CustomerType.ForeignRealCustomer:
                    return customer.NationalCode;
                default:
                    return "";
            }
        }
    }

}
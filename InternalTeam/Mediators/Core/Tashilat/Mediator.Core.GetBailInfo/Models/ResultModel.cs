using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.GetBailInfo.Models
{
    public interface IResponseModel { }
    public class ResultModel : IResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TaavonResult ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, bool isTaavon = false, AuthenticityOfGuaranteeVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isTaavon ?
                TaavonResult.Set(responseModel) :
                AnotherBankResult.Set(responseModel)
            }.ToJson();
        }
    }

    public class TaavonResult
    {
        public string GuaranteeTypeName { get; set; }
        public string ThirdPartTitle { get; set; }
        public string CustomerCertificateNumberOrRegisterationNumber { get; set; }
        public string CustomerFatherNameOrCompanyType { get; set; }
        public string CustomerNationalCode { get; set; }
        public string CustomerBirthDateOrRegisterDate { get; set; }
        public string CustomerBirthOrRegisterLocation { get; set; }
        public string GuaranteeCode { get; set; }
        public string GuaranteeAmount { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string StakeHolder { get; set; }
        public string BranchName { get; set; }
        public string GuaranteeStatusValue { get; set; }
        public string GuaranteeCurrencyName { get; set; }
        public string CustomerName { get; set; }
        public string CentralBankCode { get; set; }

        public static TaavonResult Set(AuthenticityOfGuaranteeVO responseModel)
        {
            return responseModel == null ? null : new TaavonResult
            {
                GuaranteeTypeName = responseModel.GuaranteeTypeName,
                GuaranteeCode = responseModel.GuaranteeCode,
                GuaranteeAmount = responseModel.Cost,
                IssueDate = responseModel.IssueDate,
                ExpireDate = responseModel.ExpireDate,
                StakeHolder = responseModel.StakeHolder,
                BranchName = responseModel.BranchName,
                GuaranteeStatusValue = responseModel.GuaranteeStatusValue,
                GuaranteeCurrencyName = responseModel.GuaranteeCurrencyName,
                CustomerName = responseModel.CustomerName,
                CentralBankCode = responseModel.CentralBankCode,
                ThirdPartTitle = responseModel.ThirdPartTitle,
                CustomerCertificateNumberOrRegisterationNumber = responseModel.CustomercertificateNumberOrRegisterationNumber,
                CustomerFatherNameOrCompanyType = responseModel.CustomerfatherNameOrCompanyType,
                CustomerNationalCode = responseModel.CustomernationalCode,
                CustomerBirthDateOrRegisterDate = responseModel.CustomerbirthDateOrRegisterDate,
                CustomerBirthOrRegisterLocation = responseModel.CustomerbirthOrRegisterLocation,
            };
        }
    }

    public class AnotherBankResult : TaavonResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string ThirdPartTitle { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string CustomerCertificateNumberOrRegisterationNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string CustomerFatherNameOrCompanyType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string CustomerNationalCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string CustomerBirthDateOrRegisterDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new string CustomerBirthOrRegisterLocation { get; set; }

        public string GuaranteeTypeCode { get; set; }
        public string CashAmount { get; set; }
        public string Description { get; set; }
        public string BranchCode { get; set; }
        public string GuaranteeStatusCode { get; set; }
        public string GuaranteeCurrencyCode { get; set; }
        public string CustomerAddress { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerEconomicalCode { get; private set; }

        public string GuaranteeReferenceCurrencyName { get; private set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool StakeHolderIsReal { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StakeHolderNationalCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool StakeHolderStateOwned { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StakeHolderAddress { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StakeHolderPostalCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StakeHolderCustomerNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool CustomerIsReal { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GuaranteeGamPapersInfoModel GuaranteeGamPapersInfo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<AuthenticityOfGuaranteeSecondaryCustomerInfoModel> GuaranteeSecondaryCustomerInfo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ResponseDateTime { get; private set; }

        public class GuaranteeGamPapersInfoModel
        {
            public string PurchaseInvoiceTopic { get; set; }
            public string PurchaseInvoiceNumber { get; set; }
            public string PurchaseInvoiceDate { get; set; }
        }

        public class AuthenticityOfGuaranteeSecondaryCustomerInfoModel
        {
            public string CustomerName { get; set; }
            public string CustomerAddress { get; set; }
            public string CustomerNumber { get; set; }
            public string CustomerEconomicalCode { get; set; }
            public string CustomerIsReal { get; set; }
            public string CustomerFatherNameOrCompanyType { get; set; }
            public string CustomerCertificateNumberOrRegistrationNumber { get; set; }
            public string CustomerNationalCode { get; set; }
            public string CustomerBirthDateOrRegisterDate { get; set; }
            public string CustomerBirthOrRegisterLocation { get; set; }
        }

        public static new AnotherBankResult Set(AuthenticityOfGuaranteeVO responseModel)
        {
            return responseModel == null ? null : new AnotherBankResult
            {
                GuaranteeTypeCode = responseModel.GuaranteeTypeCode,
                GuaranteeTypeName = responseModel.GuaranteeTypeName,
                GuaranteeCode = responseModel.GuaranteeCode,
                GuaranteeAmount = responseModel.Cost,
                CashAmount = responseModel.CashAmount,
                IssueDate = responseModel.IssueDate,
                ExpireDate = responseModel.ExpireDate,
                StakeHolder = responseModel.StakeHolder,
                Description = responseModel.Description,
                BranchCode = responseModel.BranchCode,
                BranchName = responseModel.BranchName,
                GuaranteeStatusValue = responseModel.GuaranteeStatusValue,
                GuaranteeStatusCode = responseModel.GuaranteeStatusCode,
                GuaranteeCurrencyName = responseModel.GuaranteeCurrencyName,
                GuaranteeCurrencyCode = responseModel.GuaranteeCurrencyCode,
                CentralBankCode = responseModel.CentralBankCode,
                CustomerName = responseModel.CustomerName,
                CustomerAddress = responseModel.CustomerAddress,
                ThirdPartTitle = responseModel.ThirdPartTitle,
                CustomerCertificateNumberOrRegisterationNumber = responseModel.CustomercertificateNumberOrRegisterationNumber,
                CustomerFatherNameOrCompanyType = responseModel.CustomerfatherNameOrCompanyType,
                CustomerNationalCode = responseModel.CustomernationalCode,
                CustomerBirthDateOrRegisterDate = responseModel.CustomerbirthDateOrRegisterDate,
                CustomerBirthOrRegisterLocation = responseModel.CustomerbirthOrRegisterLocation,
                CustomerEconomicalCode = responseModel.CustomerEconomicalCode,
                GuaranteeReferenceCurrencyName = responseModel.GuaranteeReferenceCurrencyName,
                StakeHolderIsReal = responseModel.StakeHolderIsReal,
                StakeHolderNationalCode = responseModel.StakeHolderNationalCode,
                StakeHolderStateOwned = responseModel.StakeHolderStateOwned,
                StakeHolderAddress = responseModel.StakeHolderAddress,
                StakeHolderPostalCode = responseModel.StakeHolderPostalCode,
                StakeHolderCustomerNumber = responseModel.StakeHolderCustomerNumber,
                CustomerIsReal = responseModel.CustomerIsReal,
                GuaranteeGamPapersInfo = responseModel.GuaranteeGamPapersInfo is null ? null : new GuaranteeGamPapersInfoModel
                {
                    PurchaseInvoiceTopic = responseModel.GuaranteeGamPapersInfo.PurchaseInvoiceTopic,
                    PurchaseInvoiceNumber = responseModel.GuaranteeGamPapersInfo.PurchaseInvoiceNumber,
                    PurchaseInvoiceDate = responseModel.GuaranteeGamPapersInfo.PurchaseInvoiceDate
                },
                CustomerNumber = responseModel.CustomerNumber,
                GuaranteeSecondaryCustomerInfo = responseModel.GuaranteeSecondaryCustomerInfoVOs?.AuthenticityOfGuaranteeSecondaryCustomerInfoVO?
                .Select(info => new AuthenticityOfGuaranteeSecondaryCustomerInfoModel
                {
                    CustomerName = info.CustomerName,
                    CustomerAddress = info.CustomerAddress,
                    CustomerNumber = info.CustomerNumber,
                    CustomerEconomicalCode = info.CustomerEconomicalCode,
                    CustomerIsReal = info.CustomerIsReal,
                    CustomerFatherNameOrCompanyType = info.CustomerFatherNameOrCompanyType,
                    CustomerCertificateNumberOrRegistrationNumber = info.CustomerCertificateNumberOrRegistrationNumber,
                    CustomerNationalCode = info.CustomerNationalCode,
                    CustomerBirthDateOrRegisterDate = info.CustomerBirthDateOrRegisterDate,
                    CustomerBirthOrRegisterLocation = info.CustomerBirthOrRegisterLocation
                })
                .ToList(),
                ResponseDateTime = responseModel.responseDateTime
            };
        }
    }
}
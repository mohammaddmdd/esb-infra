using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TaavonResult ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, bool isTaavon = false, ResponseModelTest responseModel = null)
        {
            return new ResultModelTest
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
        public string CustomercertificateNumberOrRegisterationNumber { get; set; }
        public string CustomerfatherNameOrCompanyType { get; set; }
        public string CustomernationalCode { get; set; }
        public string CustomerbirthDateOrRegisterDate { get; set; }
        public string CustomerbirthOrRegisterLocation { get; set; }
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

        public static TaavonResult Set(ResponseModelTest responseModel)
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
                CustomercertificateNumberOrRegisterationNumber = responseModel.CustomercertificateNumberOrRegisterationNumber,
                CustomerfatherNameOrCompanyType = responseModel.CustomerfatherNameOrCompanyType,
                CustomernationalCode = responseModel.CustomernationalCode,
                CustomerbirthDateOrRegisterDate = responseModel.CustomerbirthDateOrRegisterDate,
                CustomerbirthOrRegisterLocation = responseModel.CustomerbirthOrRegisterLocation,
            };
        }
    }

    public class AnotherBankResult : TaavonResult
    {
        public string GuaranteeTypeCode { get; set; }
        public string CashAmount { get; set; }
        public string Description { get; set; }
        public string BranchCode { get; set; }
        public string GuaranteeStatusCode { get; set; }
        public string GuaranteeFileStepValue { get; set; }
        public string GuaranteeFileStepCode { get; set; }
        public string GuaranteeCurrencyCode { get; set; }
        public string CustomerAddress { get; set; }
        public static new AnotherBankResult Set(ResponseModelTest responseModel)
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
                GuaranteeFileStepValue = responseModel.GuaranteeFileStepValue,
                GuaranteeFileStepCode = responseModel.GuaranteeFileStepCode,
                GuaranteeCurrencyName = responseModel.GuaranteeCurrencyName,
                GuaranteeCurrencyCode = responseModel.GuaranteeCurrencyCode,
                CentralBankCode = responseModel.CentralBankCode,
                CustomerName = responseModel.CustomerName,
                CustomerAddress = responseModel.CustomerAddress,
                ThirdPartTitle = responseModel.ThirdPartTitle,
                CustomercertificateNumberOrRegisterationNumber = responseModel.CustomercertificateNumberOrRegisterationNumber,
                CustomerfatherNameOrCompanyType = responseModel.CustomerfatherNameOrCompanyType,
                CustomernationalCode = responseModel.CustomernationalCode,
                CustomerbirthDateOrRegisterDate = responseModel.CustomerbirthDateOrRegisterDate,
                CustomerbirthOrRegisterLocation = responseModel.CustomerbirthOrRegisterLocation,
            };
        }
    }
}

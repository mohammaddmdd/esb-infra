using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.GetCardInformation.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerFullName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CardState { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MainAccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Address { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CardType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<SubAccountNumberModel> SubAccountNumbers { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static ResultModel Create(Message message, CardInfoVO response = null)
        {
            var rootSubsidiaryAccountNumbers = response?.SubsidiaryAccountNumbers.String?.Select(s => new SubAccountNumberModel
            {
                SubAccountNumber = string.IsNullOrEmpty(s) ? "" : s
            }).ToList();

            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                CustomerFullName = response?.CustomerFullName,
                AccountType = response?.AccountType,
                Address = response?.Address,
                CardState = response?.CardState,
                CardType = response?.CardType,
                Mobile = response?.Mobile,
                NationalCode = response?.Nin,
                MainAccountNumber = response?.MainAccountNumber,
                SubAccountNumbers = rootSubsidiaryAccountNumbers,
                ResultData = ResultDataModel.Create(response)
            };
        }
    }
    public class ResultDataModel
    {
        public string CustomerFullName { get; set; }
        public string CardState { get; set; }
        public string MainAccountNumber { get; set; }
        public string AccountType { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string Mobile { get; set; }
        public string CardType { get; set; }
        public List<SubAccountNumberModel> SubAccountNumbers { get; set; }
        public string CardOwnerCustomerNumber { get; set; }
        public string CardHolderCustomerNumber { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string CreditLimit { get; set; }
        public string OpenToBuy { get; set; }
        public bool IsSupplementary { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Pin2State { get; set; }
        public string Pin2ValidationType { get; set; }
        public string CardGroupName { get; set; }
        public string CardServiceProfileDesc { get; set; }
        public string PasswordRetriedCount { get; set; }
        public string ChangeStateCauseDesc { get; set; }
        public string FeeProfileName { get; set; }
        public string PhysicalCardState { get; set; }
        public string CardOwnerFullName { get; set; }
        public string Cvv2 { get; set; }
        public bool HasPinBlock { get; set; }
        public int Pin1State { get; set; }
        public int Pin1ValidationType { get; set; }
        public int CardGroupCode { get; set; }

        public static ResultDataModel Create(CardInfoVO response)
        {
            if (response == null)
                return null;

            var resultDataSubsidiaryAccountNumbers = (response.SubsidiaryAccountNumbers.String != null &&
                response.SubsidiaryAccountNumbers.String.Any(x => !string.IsNullOrEmpty(x))) ?
                response.SubsidiaryAccountNumbers.String.Where(x => !string.IsNullOrEmpty(x)).Select(s => new SubAccountNumberModel
                {
                    SubAccountNumber = string.IsNullOrEmpty(s) ? "" : s
                }).ToList() : null;

            return new ResultDataModel()
            {


                AccountType = response.AccountType,
                Address = response.Address,
                BranchCode = response.BranchCode,
                Pin2State = response.Pin2State,
                BranchName = response.BranchName,
                CardGroupName = response.CardGroupName,
                CardHolderCustomerNumber = response.CardHolderCustomerNumber,
                CardOwnerCustomerNumber = response.CardOwnerCustomerNumber,
                CardOwnerFullName = response.CardOwnerFullName,
                CardServiceProfileDesc = response.CardServiceProfileDesc,
                CardState = response.CardState,
                CardType = response.CardType,
                ChangeStateCauseDesc = response.ChangeStateCauseDesc,
                CreditLimit = response.CreditLimit,
                CustomerFullName = response.CustomerFullName,
                Cvv2 = response.Cvv2,
                ExpireDate = response.ExpireDate,
                FeeProfileName = response.FeeProfileName,
                HasPinBlock = response.HasPinBlock,
                IssueDate = response.IssueDate,
                IsSupplementary = response.IsSupplementary,
                MainAccountNumber = response.MainAccountNumber,
                Mobile = response.Mobile,
                NationalCode = response.Nin,
                OpenToBuy = response.OpenToBuy,
                PasswordRetriedCount = response.PasswordRetriedCount,
                PhysicalCardState = response.PhysicalCardState,
                Pin1State = response.Pin1State,
                Pin1ValidationType = response.Pin1ValidationType,
                Pin2ValidationType = response.Pin2ValidationType,
                SubAccountNumbers = resultDataSubsidiaryAccountNumbers,
                CardGroupCode = response.CardGroupCode

            };
        }
    }

    public class SubAccountNumberModel
    {
        public string SubAccountNumber { get; set; }
    }
}

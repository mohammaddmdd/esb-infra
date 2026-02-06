using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.In.InquiryIbanCbi.Result
{
    public class ResponseModel
    {
        public ResponseModel()
        {
            AccountOwner = new List<AccountOwner>() { new AccountOwner() };
            RequestedIban = string.Empty;
            ReferenceNumber = string.Empty;
            AccountNumber = string.Empty;
            AccountStatus = string.Empty;
            AccountComment = string.Empty;
            PaymentCode = string.Empty;
            PaymentCodeValid = string.Empty;
        }
        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public List<AccountOwner> AccountOwner { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }

        internal static ResponseModel Set(InquiryResultModel inquiryResultModel, ExtraResponseModel extraValues, string accountStatus, bool? pmntCdValid = null)
        {
            var paymentCodeValid = pmntCdValid != null ? pmntCdValid.Value : inquiryResultModel?.ResultData?.PaymentCodeValid;
            var accountComment = inquiryResultModel == null ? string.Empty :
                inquiryResultModel.ResultData == null ? inquiryResultModel.Message : inquiryResultModel.ResultData.AccountComment;

            return new ResponseModel()
            {
                RequestedIban = string.IsNullOrWhiteSpace(inquiryResultModel?.ResultData?.Iban) ? extraValues.RequestedIban : inquiryResultModel.ResultData.Iban,
                ReferenceNumber = extraValues.ReferenceNumber,
                AccountNumber = inquiryResultModel?.ResultData?.DepositNumber ?? string.Empty,
                AccountStatus = accountStatus,
                AccountComment = accountComment,
                PaymentCode = extraValues.PaymentCode,
                PaymentCodeValid = paymentCodeValid == null ? string.Empty : paymentCodeValid.Value ? "1" : "0",
                AccountOwner = inquiryResultModel?.ResultData?.SharedCustomers?.Select(i => new AccountOwner
                {
                    FirstName = i?.FirstName ?? string.Empty,
                    LastName = i?.LastName ?? string.Empty
                }).ToList() ?? new List<AccountOwner>() { new AccountOwner() }
            };
        }
    }

    public class AccountOwner
    {
        public AccountOwner()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

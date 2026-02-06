using Mediator.Ex.In.InquiryIbanReceiveCbi.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models
{
    public class Result
    {
        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public List<AccountOwnerResult> AccountOwner { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }
        public static Result CreateSuccess(InputRequest inputRequest, Response response)
        {
            if (response?.ResultData is null)
                return null;
            return new Result
            {
                AccountComment = response.ResultData.AccountComment,
                AccountNumber = response.ResultData.DepositNumber ?? string.Empty,
                AccountOwner = response.ResultData.SharedCustomers != null && response.ResultData.SharedCustomers.Any() ? response.ResultData.SharedCustomers?.Select(AccountOwnerResult.Create).ToList() : new List<AccountOwnerResult> { new AccountOwnerResult() },
                AccountStatus = response.ResultData.AccountStatus,
                PaymentCode = response.ResultData.PaymentCode,
                PaymentCodeValid = response.ResultData.PaymentCodeValid is null || response.ResultData.PaymentCodeValid == false ? "0" : "1",
                ReferenceNumber = inputRequest.ReferenceNumber,
                RequestedIban = inputRequest.Iban
            };
        }

        public static Result CreateUnsuccess(InputRequest inputRequest, Response response)
        {
            if (inputRequest is null)
                return null;

            return new Result
            {
                AccountComment = response.Message,
                AccountNumber = string.Empty,
                AccountOwner = new List<AccountOwnerResult> { new AccountOwnerResult() },
                AccountStatus = "06",
                PaymentCode = inputRequest.PaymentCode,
                PaymentCodeValid = "0",
                ReferenceNumber = inputRequest.ReferenceNumber,
                RequestedIban = inputRequest.Iban
            };
        }
    }
}

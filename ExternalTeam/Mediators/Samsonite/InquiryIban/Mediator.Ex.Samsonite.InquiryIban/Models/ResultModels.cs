using Mediator.Ex.Samsonite.InquiryIban.Models.SubModels;

namespace Mediator.Ex.Samsonite.InquiryIban.Models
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
            if (response?.Data is null)
                return null;
            return new Result
            {
                AccountComment = response.Data.AccountComment,
                AccountNumber = response.Data.AccountNumber,
                AccountOwner = !string.IsNullOrWhiteSpace(response.Data.FullName) ? [AccountOwnerResult.Create(response.Data)] : new List<AccountOwnerResult> { new AccountOwnerResult() },//response.ResultData.SharedCustomers != null && response.ResultData.SharedCustomers.Any() ? response.ResultData.SharedCustomers?.Select(AccountOwnerResult.Create).ToList() : ,
                AccountStatus = "02",//AccountStatusType.Active
                PaymentCode = "1",
                PaymentCodeValid = "1",
                ReferenceNumber = inputRequest.ReferenceNumber,
                RequestedIban = response.Data.Iban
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
                AccountStatus = "06",//AccountStatusType.Error
                PaymentCode = inputRequest.PaymentCode,
                PaymentCodeValid = "0",
                ReferenceNumber = inputRequest.ReferenceNumber,
                RequestedIban = inputRequest.Iban
            };
        }
    }
}

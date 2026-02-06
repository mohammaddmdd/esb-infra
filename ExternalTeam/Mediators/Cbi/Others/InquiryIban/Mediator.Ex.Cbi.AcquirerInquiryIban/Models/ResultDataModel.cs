using Newtonsoft.Json;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class ResultData
    {
        public string RequestedIban { get; set; }

        public string ReferenceNumber { get; set; }

        public string OriginalKey { get; set; }

        public string AccountNumber { get; set; }

        public string AccountStatus { get; set; }

        public string AccountComment { get; set; }

        public List<AccountOwnerResult> AccountOwners { get; set; }

        public string PaymentCode { get; set; }

        public string PaymentCodeValid { get; set; }

        public string Reserve01 { get; set; }

        public string Reserve02 { get; set; }

        public string Reserve03 { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsGovernmentIban { get; set; }

        internal static ResultData Set(Response responseModel, Result nonGovermentalResponse, string originalKey, bool acquirerInquiryIsGovernmentIban, bool showIsGovernmentIban, bool? isGovernmentIbanPattern = null)
        {
            if (responseModel == null)
                return null;

            return new ResultData()
            {
                RequestedIban = responseModel.RequestedIban,
                ReferenceNumber = responseModel.ReferenceNumber,
                OriginalKey = string.IsNullOrWhiteSpace(responseModel.OriginalKey) ? originalKey : responseModel.OriginalKey,
                AccountNumber = responseModel.AccountNumber,
                AccountStatus = responseModel.AccountStatus,
                AccountComment = responseModel.AccountComment,
                AccountOwners = responseModel.AccountOwners?.Where(o => !string.IsNullOrWhiteSpace(o.FirstName) || !string.IsNullOrWhiteSpace(o.LastName)).Select(AccountOwnerResult.Set).ToList(),
                PaymentCode = acquirerInquiryIsGovernmentIban ? nonGovermentalResponse?.ResultData?.PaymentCode : (!string.IsNullOrWhiteSpace(responseModel.PaymentCode) ? responseModel.PaymentCode : responseModel.PaymentId),
                PaymentCodeValid = !string.IsNullOrWhiteSpace(responseModel.PaymentCodeValid) ? responseModel.PaymentCodeValid : responseModel.PaymentIdValid,
                Reserve01 = responseModel.Reserve01,
                Reserve02 = responseModel.Reserve02,
                Reserve03 = responseModel.Reserve03,
                IsGovernmentIban = showIsGovernmentIban ? isGovernmentIbanPattern : null,
            };
        }
    }
}

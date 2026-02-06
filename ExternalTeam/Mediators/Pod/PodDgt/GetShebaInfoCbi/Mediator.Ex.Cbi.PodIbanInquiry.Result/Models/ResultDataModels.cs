using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Result.Models
{
    public class ResultData
    {
        public string RequestedIban { get; set; }

        public string ReferenceNumber { get; set; }

        public string OriginalKey { get; set; }

        public string AccountNumber { get; set; }

        public string AccountStatus { get; set; }

        public string AccountComment { get; set; }

        public List<ResultAccountOwner> AccountOwners { get; set; }

        public string PaymentCode { get; set; }

        public string PaymentCodeValid { get; set; }

        public string Reserve01 { get; set; }

        public string Reserve02 { get; set; }

        public string Reserve03 { get; set; }

        internal static ResultData Set(PodResponse response, string originalKey)
        {
            var res = response?.ResultData?.Result;

            return new ResultData()
            {
                RequestedIban = res?.RequestedIban,
                ReferenceNumber = res?.ReferenceNumber,
                OriginalKey = originalKey,
                AccountNumber = res?.AccountNumber,
                AccountStatus = res?.AccountStatus,
                AccountComment = res?.AccountComment,
                AccountOwners = res?.AccountOwners != null && res.AccountOwners.Any() ? res?.AccountOwners?.Where(o => !string.IsNullOrWhiteSpace(o.FirstName) || !string.IsNullOrWhiteSpace(o.LastName)).Select(ResultAccountOwner.Set).ToList() : null,
                PaymentCode = res?.PaymentCode,
                PaymentCodeValid = res?.PaymentCodeValid,
                //Reserve01 = res?.Reserve01,
                //Reserve02 = res?.Reserve02,
                //Reserve03 = res?.Reserve03
            };
        }
    }
}

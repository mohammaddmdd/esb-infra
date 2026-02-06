using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels
{
    public class ResultDetailResponse
    {
        [JsonProperty("stampType")]
        public string StampType { get; set; }

        [JsonProperty("paymentIdentity")]
        public string PaymentIdentity { get; set; }

        [JsonProperty("paymentAccountNumber")]
        public string PaymentAccountNumber { get; set; }

        [JsonProperty("paymentCardNumber")]
        public string PaymentCardNumber { get; set; }

        [JsonProperty("paymentShebaNumber")]
        public string PaymentShebaNumber { get; set; }

        [JsonProperty("stampInfos")]
        public List<string> StampInfos { get; set; }

        [JsonProperty("isPay")]
        public bool? IsPay { get; set; }

        [JsonProperty("stampCount")]
        public int? StampCount { get; set; }

        [JsonProperty("billAmount")]
        public long? BillAmount { get; set; }

        [JsonProperty("billCreateDate")]
        public long? BillCreateDate { get; set; }
    }

    public class ResultDetail
    {
        public string StampType { get; set; }

        public string PaymentIdentity { get; set; }

        public string PaymentAccountNumber { get; set; }

        public string PaymentCardNumber { get; set; }

        public string PaymentShebaNumber { get; set; }

        public List<string> StampInfos { get; set; }

        public bool? IsPay { get; set; }

        public int? StampCount { get; set; }

        public long? BillAmount { get; set; }

        public long? BillCreateDate { get; set; }

        public static ResultDetail Set(ResultDetailResponse response)
        {
            if (response is null)
                return null;

            return new ResultDetail
            {
                StampType = response.StampType,
                PaymentIdentity = response.PaymentIdentity,
                PaymentAccountNumber = response.PaymentAccountNumber,
                PaymentCardNumber = response.PaymentCardNumber,
                PaymentShebaNumber = response.PaymentShebaNumber,
                StampInfos = response.StampInfos,
                IsPay = response.IsPay,
                StampCount = response.StampCount,
                BillAmount = response.BillAmount,
                BillCreateDate = response.BillCreateDate,
            };
        }
    }
}

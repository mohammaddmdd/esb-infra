using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Stamp.BuyStamp.Models.SubModels
{
    public class ApiGatewayData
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
        public List<string>? StampInfos { get; set; }

        [JsonProperty("isPay")]
        public bool? IsPay { get; set; }

        [JsonProperty("stampCount")]
        public int? StampCount { get; set; }

        [JsonProperty("billAmount")]
        public long? BillAmount { get; set; }

        [JsonProperty("billCreateDate")]
        public long? BillCreateDate { get; set; }
    }

    public class ApiGatewayDataResult
    {
        public string StampType { get; set; }

        public string PaymentIdentity { get; set; }

        public string PaymentAccountNumber { get; set; }

        public string PaymentCardNumber { get; set; }

        public string PaymentShebaNumber { get; set; }

        public List<string>? StampInfos { get; set; }

        public bool? IsPay { get; set; }

        public int? StampCount { get; set; }

        public long? BillAmount { get; set; }

        public long? BillCreateDate { get; set; }

        public static ApiGatewayDataResult Create(ApiGatewayData data)
        {
            if (data is null)
                return null;

            return new ApiGatewayDataResult
            {
                StampType = data.StampType,
                PaymentIdentity = data.PaymentIdentity,
                PaymentAccountNumber = data.PaymentAccountNumber,
                PaymentCardNumber = data.PaymentCardNumber,
                PaymentShebaNumber = data.PaymentShebaNumber,
                StampInfos = data.StampInfos,
                IsPay = data.IsPay,
                BillAmount = data.BillAmount,
                BillCreateDate = data.BillCreateDate,
                StampCount = data.StampCount,
            };
        }
    }
}

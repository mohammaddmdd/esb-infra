using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Stamp.BuyStamp.Models.SubModels
{
    public class ApiGatewayDataResponse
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
        public long? StampCount { get; set; }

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

        public List<string> StampInfos { get; set; }

        public bool? IsPay { get; set; }

        public long? StampCount { get; set; }

        public long? BillAmount { get; set; }

        public string BillCreateDate { get; set; }

        public static ApiGatewayDataResult Create(ApiGatewayDataResponse apiGateway)
        {
            if (apiGateway is null)
                return null;

            return new ApiGatewayDataResult
            {
                IsPay = apiGateway.IsPay,
                StampType = apiGateway.StampType,   
                StampCount = apiGateway.StampCount, 
                StampInfos = apiGateway.StampInfos,
                BillAmount = apiGateway.BillAmount,
                BillCreateDate = apiGateway.BillCreateDate.ToSafeString(),
                PaymentIdentity = apiGateway.PaymentIdentity,
                PaymentCardNumber = apiGateway.PaymentCardNumber,
                PaymentShebaNumber = apiGateway.PaymentShebaNumber,
                PaymentAccountNumber = apiGateway.PaymentAccountNumber,
            };
        }
    }
}
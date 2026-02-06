using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Stamp.BuyStamp.Models.SubModels
{
    public class ApiGatewayDataResponse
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
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Stamp.ReservedStampInquiry.Models.SubModels
{
    public class ResultDetailResponse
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

    public class ResultDetailResult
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

        public static ResultDetailResult Set(ResultDetailResponse response)
        { 
            if(response is null)
                return null;

            return new ResultDetailResult
            {
                BillAmount = response.BillAmount,
                BillCreateDate = response.BillCreateDate.ToSafeString(),
                IsPay = response.IsPay,
                PaymentAccountNumber = response.PaymentAccountNumber,
                PaymentCardNumber = response.PaymentCardNumber,
                PaymentIdentity = response.PaymentIdentity,
                PaymentShebaNumber = response.PaymentShebaNumber,
                StampInfos = response.StampInfos,
                StampCount = response.StampCount,
                StampType = response.StampType                
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PromissoryFinalize.Result.Models.SubModels
{
    public class ResultData
    {
        public string State { get; set; }
        
        public string MultiSignedIssuePdf { get; set; }

        public string PromissoryId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserReferenceNumber { get; set; }                

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PaymentId { get; set; }

        internal static ResultData Set(SaftehInputRequest saftehInputRequest, SatnaInputRequest satnaInputRequest)
        {
            if (saftehInputRequest is null && satnaInputRequest is null)
                return null;

            return new ResultData()
            {
                PromissoryId = saftehInputRequest?.ResultData?.PromissoryId,
                MultiSignedIssuePdf = saftehInputRequest?.ResultData?.MultiSignedIssuePdf,
                UserReferenceNumber = satnaInputRequest?.UserReferenceNumber,
                TransactionDate = satnaInputRequest?.TransactionDate,
                TransactionId = satnaInputRequest?.TransactionId,
                TransactionCode = satnaInputRequest?.TransactionCode,
                PaymentId = saftehInputRequest?.ResultData?.PaymentId,
                State = saftehInputRequest?.ResultData?.State
            };
        }
    }
}

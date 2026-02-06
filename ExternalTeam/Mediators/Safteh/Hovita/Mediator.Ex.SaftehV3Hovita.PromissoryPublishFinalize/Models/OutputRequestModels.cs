using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }
    }

    public class OutputRequestV1 : OutputRequest
    {                       
        [JsonProperty("paymentId")]
        public long PaymentId { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        public static OutputRequestV1 Create(InputRequest inputRequest)
        {
            return new OutputRequestV1
            {               
                SignedPdf = inputRequest.SignedPdf,
                RequestId=inputRequest.RequestId,
                PaymentId = inputRequest.PaymentId,
            };
        }
    }

    public class OutputRequestV2 : OutputRequest
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }
        
        public static OutputRequestV2 Create(InputRequest inputRequest)
        {
            return new OutputRequestV2
            {
                PromissoryId = inputRequest.PromissoryId,
                SignedPdf = inputRequest.SignedPdf                
            };
        }
    }
}
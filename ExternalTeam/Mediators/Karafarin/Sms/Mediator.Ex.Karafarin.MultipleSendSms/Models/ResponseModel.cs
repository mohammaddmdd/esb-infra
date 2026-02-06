//using Newtonsoft.Json;
//using Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels;


//namespace Mediator.Ex.Karafarin.MultipleSendSms.Models
//{
//    [JsonObject("SmsSuccessResponseDTO")]
//    public class Response
//    {
//        public SuccessResponse SuccessResponse { get; set; }    

//        public FailedResponse FailedResponse { get; set; }
//    }
    
//    public class SuccessResponse
//    {
//        [JsonProperty("description")]
//        public string Description { get; set; }

//        [JsonProperty("status")]
//        public string Status { get; set; }

//        [JsonProperty("timestamp")]
//        public long Timestamp { get; set; }

//        [JsonProperty("timestampStr")]
//        public string TimestampStr { get; set; }

//        [JsonProperty("trackingCode")]
//        public TrackingCode TrackingCode { get; set; }

//    }

//    public class FailedResponse
//    {
//        [JsonProperty("errorCode")]
//        public string ErrorCode { get; set; }

//        [JsonProperty("errorDesc")]
//        public string ErrorDescription { get; set; }

//        [JsonProperty("errorDetails")]
//        public ErrorDetails ErrorDetails { get; set; }
//    }
//}

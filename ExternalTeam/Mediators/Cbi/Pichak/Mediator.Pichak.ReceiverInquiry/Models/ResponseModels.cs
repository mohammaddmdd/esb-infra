using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Pichak.ReceiverInquiry.Models
{
    public class Response
    {
        [JsonProperty("receiversList")]
        public List<PichakResponseReceiver> ReceiversList { get; set; }
    }

    public class PichakResponseReceiver
    {
        [JsonProperty("receiverName")]
        public string ReceiverName { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        [JsonProperty("inquiryResult")]
        public string InquiryResult { get; set; }
    }

    public interface IResponse
    {
    }

    public class PichackFailedResponseModel : IResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class PichackFailedValidationResponseModel : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }
        public string errorCode { get; set; }
    }
}

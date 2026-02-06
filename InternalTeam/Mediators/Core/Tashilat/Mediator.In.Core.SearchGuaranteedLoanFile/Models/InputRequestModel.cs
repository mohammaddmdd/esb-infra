using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchGuaranteedLoanFile.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }
        public string LoanTypeCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }
        public string FileNumber { get; set; }
        public string StatusCode { get; set; }
        [JsonProperty(Required = Required.Always)] 
        public int FirstIndex { get; set; }
        [JsonProperty(Required = Required.Always)] 
        public int MaxCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EffectiveDate { get; set; }
        public string ManualId { get; set; }
    }
}


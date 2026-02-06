using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.AccountBalanceHistory.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }
        //public ReportType? Type { get; set; }

    }
    //public enum ReportType
    //{
    //    Pdf, 
    //    Xlsx, 
    //    XML
    //}
}

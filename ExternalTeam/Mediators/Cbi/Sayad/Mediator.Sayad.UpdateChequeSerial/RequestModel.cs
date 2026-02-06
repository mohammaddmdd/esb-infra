using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Sayad.UpdateChequeSerial
{
    internal class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:35)=>1114")]
        public string RequestCode { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public List<InquiryandSerialNoCheque> InquiryandSerialNoCheques { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:7)=>1114")]
        public string OwnerBranchCode { get; set; }
    }

    internal class InquiryandSerialNoCheque
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:16)=>1114")]
        public string InquirySerial { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SeriesNO { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SerialNO { get; set; }
    }
}

using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.ChequeUnblock
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Unblocker Unblocker { get; set; }

        public UnblockerAgent UnblockerAgent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string RequestDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1114")]
        public string LetterNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1194")]
        public string LetterDate { get; set; }

        internal void ValidateRequest()
        {
            if (!PersianDateTimeHelper.TryParse(RequestDate.PadRight(17, '0'), out _))
                throw new MediatorException("RequestInvalid", 1038, new List<ErrorItem> { new ErrorItem { Code = 1194, ParamName = "RequestDate", ParamPath = "RequestDate" } });
        }
    }

    public class Unblocker
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class UnblockerAgent
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Pichak.CancelCheque.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:250)=>1114")]
        public string CancelDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PureCanceller Canceller { get; set; }

        public PureCancellerAgent CancellerAgent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string CancelDate { get; set; }

        internal void ValidateRequest()
        {
            if (!PersianDateTimeHelper.TryParse(CancelDate.PadRight(17, '0'), out _))
                throw new MediatorException("Invalid CancelDate", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1194, ParamName = "CancelDate", ParamPath = "CancelDate" } });
        }
    }

    public class CancellerBase
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class PureCanceller : CancellerBase
    {
    }

    public class PureCancellerAgent : CancellerBase
    {
    }
}

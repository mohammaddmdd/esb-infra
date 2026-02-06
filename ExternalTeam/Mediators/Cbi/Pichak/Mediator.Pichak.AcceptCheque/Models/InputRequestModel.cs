using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Pichak.AcceptCheque.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1)=>1194")]
        public int Accept { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:250)=>1114")]
        public string AcceptDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PureAcceptor Acceptor { get; set; }

        public PureAcceptorAgent AcceptorAgent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string AcceptDate { get; set; }

        internal void Validate()
        {
            if (!PersianDateTimeHelper.TryParse(AcceptDate.PadRight(17, '0'), out _))
                throw new MediatorException("Invalid AcceptDate", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1194, ParamName = "AcceptDate", ParamPath = "AcceptDate" } });
        }
    }

    public class Accept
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

    public class PureAcceptor : Accept
    {

    }

    public class PureAcceptorAgent : Accept
    {
    }
}

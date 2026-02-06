using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Sayad.UpdateAcceptInquiry
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:35)=>1114")]
        public string RequestCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int InquiryTypeCode { get; set; }
    }
}

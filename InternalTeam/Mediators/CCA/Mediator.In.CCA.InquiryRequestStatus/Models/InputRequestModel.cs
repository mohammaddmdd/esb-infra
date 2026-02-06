using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.CCA.InquiryRequestStatus.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody

    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestNumber { get; set; }
        public List<string> CustomerNumbers { get; set; }
    }
}


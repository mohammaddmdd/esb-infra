using Mediator.Dgt.PodDgt.PodBillInquiry.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Type { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Parameter { get; set; }
        public string SecondParameter { get; set; }
        public string Info { get; set; }

        internal void ValidateRequest(string forbidenType)
        {
            if (Type == forbidenType)
            {
                throw new MediatorException("InvalidSize", 1038, new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError(3558, "Type") });
            }
        }
    }
}

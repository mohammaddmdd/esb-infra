using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Helpers;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models
{
    public class InputRequest
    {

        public string Id { get; set; }

        public string BusinessId { get; set; }

        public string Uri { get; set; }

        public bool? Active { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Offset { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Size { get; set; }

        internal void Validate(long maxSize, bool checkOnSize)
        {
            if (checkOnSize && Size.ToSafeLong() > maxSize)
                throw new MediatorException("InvalidOffsetOrSize", (int)RsCodeType.WrongInputParameters,
                    new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)RsCodeType.MaxLimit, "Size") });
        }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.In.CCA.GetLast.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid ProcessBusinessId { get; set; }

        public List<Parameter> SearchParameters { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Status { get; set; }

        public class Parameter
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }
    }
}

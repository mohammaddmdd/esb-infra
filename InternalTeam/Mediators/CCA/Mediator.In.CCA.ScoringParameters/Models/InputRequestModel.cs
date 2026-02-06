using Newtonsoft.Json;
using System;

namespace Mediator.In.CCA.ScoringParameters.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid ProcessBusinessId { get; set; }
    }
}
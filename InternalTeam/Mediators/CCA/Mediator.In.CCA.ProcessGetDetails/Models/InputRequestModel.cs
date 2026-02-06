using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.In.CCA.ProcessGetDetails.Models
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

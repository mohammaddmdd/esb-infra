using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;


namespace Mediator.In.CCA.InquiryScoring.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid ProcessBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid RequestId { get; set; }
    }
}
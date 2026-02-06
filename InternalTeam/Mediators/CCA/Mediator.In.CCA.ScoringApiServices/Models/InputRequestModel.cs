using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;


namespace Mediator.In.CCA.ScoringApiServices.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid ProcessBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Parameter> SearchParameters { get; set; }

    }

    public class Parameter
    {
        public string Name { get; set; }
        public string Value { get; set; }

    }
}

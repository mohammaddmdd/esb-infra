using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.In.CCA.ScoringByApiServices.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        public Guid ProcessBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsMustCreateNew { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public bool IsMustOverride { get; set; }
        public int? ValidityPeriodHours { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Guid RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Parameter> CalculateParameters { get; set; }
     
        [JsonProperty(Required = Required.Always)]
        public List<Parameter> SearchParameters { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> ApiServicesToBeCalled { get; set; }

    }

    public class Parameter
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.ScoringGetLastDetails.Models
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

        public string Status { get; set; }

        public void Validation()
        {
            var errorItems = new List<ErrorItem>();

            if (!SearchParameters.Any())
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "SearchParameters", ParamPath = "SearchParameters" });
            }
            else
            {
                var index = 0;
                SearchParameters.ForEach(item =>
                {
                    if (string.IsNullOrWhiteSpace(item.Name))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, ParamName = "Name", ParamPath = $"SearchParameters[{index}].Name" });
                    }
                    if (string.IsNullOrWhiteSpace(item.Value))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, ParamName = "Value", ParamPath = $"SearchParameters[{index}].Value" });
                    }
                    index++;
                });
            }

            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }

    public class Parameter
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
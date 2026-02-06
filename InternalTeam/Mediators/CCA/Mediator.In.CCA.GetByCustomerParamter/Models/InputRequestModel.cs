using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.CCA.GetByCustomerParamter.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public Guid ScoringSubscriberBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public Guid ProcessBusinessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Parameter> SearchParameters { get; set; }

        public void Validation()
        {
            var errorItems = new List<ErrorItem>();
            if (SearchParameters.Count == 0)
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "SearchParameters", ParamPath = "SearchParameters" });
            }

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

            if (errorItems.Count != 0)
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

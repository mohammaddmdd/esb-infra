using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.ConfSFConfiguration.Models.SubModels
{
    public class ConfSFConfigurationInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:128)=>1114")]
        public string Key { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:1024)=>1114")]
        public string Value { get; set; }        
    }

    public class ConfSFConfigurationOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public string Key { get; set; }

        public string Value { get; set; }

        public static ConfSFConfigurationOutput Set(ConfSFConfigurationInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new ConfSFConfigurationOutput
            {
                Operation = inputRequest.Operation,
                Key = inputRequest.Key,
                Value = inputRequest.Value
            };
        }
    }
}

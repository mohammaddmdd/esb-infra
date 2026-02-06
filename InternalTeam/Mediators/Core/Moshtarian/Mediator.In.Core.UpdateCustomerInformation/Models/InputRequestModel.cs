using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateCustomerInformation.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Education { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BirthLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisterLocation { get; set; }
        public string NationalCodeSerialNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CellPhoneNumber { get; set; }
        public List<JobInfo> CreateJob { get; set; }

    }

    public class JobInfo
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }
}

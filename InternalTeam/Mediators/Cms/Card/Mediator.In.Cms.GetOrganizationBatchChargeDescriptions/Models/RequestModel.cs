using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }
      
        [JsonProperty(Required = Required.Always)]
        public long OrganizationId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long BatchId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }
        
    }
}

using Newtonsoft.Json;

namespace Mediator.In.Core.CreateCustomerJob.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long JobType { get; set; }

        public string Description { get; set; }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.GetCustomerAccountLightList.Models
{
    public class InputRequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerId { get; set; }
        public string NationalId { get; set; }
        public List<string> RelationTypeList { get; set; }
        public bool SimplifyMode { get; set; } = false;
        public int? FirstIndex { get; set; }
        public int? MaxCount { get; set; }
    }
}

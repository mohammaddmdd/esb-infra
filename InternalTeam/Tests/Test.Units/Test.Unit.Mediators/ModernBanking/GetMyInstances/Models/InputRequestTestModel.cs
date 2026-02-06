using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.ModernBanking.GetMyInstances.Models
{
    public interface IRequestBody { }

    public class InputRequestTestModel : IRequestBody
    {
        public int? PageSize { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int PageNumber { get; set; }
        public int? Type { get; set; }
        public int? Id { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string StartedFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string StartedTo { get; set; }
        public List<int> Status { get; set; }
    }
}

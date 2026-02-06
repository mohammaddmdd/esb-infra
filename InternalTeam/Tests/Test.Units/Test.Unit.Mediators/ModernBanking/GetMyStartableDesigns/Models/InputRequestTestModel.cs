using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Models
{
    public interface IRequestBody { }

    public class InputRequestTestModel : IRequestBody
    {
        public int? PageSize { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int PageNumber { get; set; }
        public bool? IsEnable { get; set; }
        public int? Id { get; set; }
        public string Title { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string CreationTimestampFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string CreationTimestampTo { get; set; }
    }
}

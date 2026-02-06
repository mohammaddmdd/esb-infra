using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("order_id")]
        public string OrderId { get; set; }
    }
}

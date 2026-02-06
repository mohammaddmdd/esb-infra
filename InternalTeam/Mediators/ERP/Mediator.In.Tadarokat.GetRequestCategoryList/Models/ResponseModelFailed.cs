using Newtonsoft.Json;

namespace Mediator.In.Tadarokat.GetRequestCategoryList.Models
{
    public class ResponseModelFailed
    {
        [JsonProperty("Message")]
        public string Message { get; set; }
    }
}

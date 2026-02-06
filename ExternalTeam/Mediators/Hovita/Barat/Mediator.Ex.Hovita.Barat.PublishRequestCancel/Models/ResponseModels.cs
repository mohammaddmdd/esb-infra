using Newtonsoft.Json;
using Mediator.Ex.Hovita.Barat.PublishRequestCancel.Models.SubModels;

namespace Mediator.Ex.Hovita.Barat.PublishRequestCancel.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}

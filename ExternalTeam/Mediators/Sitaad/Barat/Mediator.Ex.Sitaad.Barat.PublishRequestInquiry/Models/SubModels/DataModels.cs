using Mediator.Ex.Sitaad.Barat.PublishRequestInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishRequestInquiry.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }

    }

}

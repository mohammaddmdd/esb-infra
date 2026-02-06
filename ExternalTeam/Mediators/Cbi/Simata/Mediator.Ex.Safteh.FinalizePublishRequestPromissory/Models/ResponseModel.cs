using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }        

        [JsonProperty("info")]
        public Info Info { get; set; }       
    }

    public class Info
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}

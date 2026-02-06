using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.ClearanceInquiry.Models.SubModels
{
    public class Data
    {
        [JsonProperty("ResultValue")]
        public string ResultValue { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }        
    }
}

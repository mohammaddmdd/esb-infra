using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class Data
    {
        [JsonProperty("Result")]
        public DataResultResponse Result { get; set; }

        [JsonProperty("TheCCompany")]
        public CompanyResponse Company { get; set; }        
    }
}

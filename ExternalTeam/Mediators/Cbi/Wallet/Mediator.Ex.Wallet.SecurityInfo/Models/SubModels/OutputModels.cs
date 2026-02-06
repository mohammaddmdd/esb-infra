using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class Output
    {
        [JsonProperty("personalDto")]
        public PersonalInformationResponse PersonalDto { get; set; }
    }
}

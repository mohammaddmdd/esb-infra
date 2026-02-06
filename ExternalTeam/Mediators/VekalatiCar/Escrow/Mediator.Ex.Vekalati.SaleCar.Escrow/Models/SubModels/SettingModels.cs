using Newtonsoft.Json;

namespace Mediator.Ex.Vekalati.SaleCar.Escrow.Models.SubModels
{
    public class Setting
    {
        [JsonProperty("success")]
        public string Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("successBoolean")]
        public string SuccessBoolean { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }

    }
}

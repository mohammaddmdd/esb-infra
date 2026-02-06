using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseCostSetting
    {
        [JsonProperty("max")]
        public long? Max { get; set; }

        [JsonProperty("maxDescription")]
        public string MaxDescription { get; set; }

        [JsonProperty("min")]
        public long? Min { get; set; }

        [JsonProperty("minDescription")]
        public string MinDescription { get; set; }
    }
}

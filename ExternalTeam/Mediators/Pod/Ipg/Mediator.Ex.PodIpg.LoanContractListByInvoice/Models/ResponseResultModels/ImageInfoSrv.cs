using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class ImageInfoSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("hashCode")]
        public string HashCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("actualWidth")]
        public long? ActualWidth { get; set; }

        [JsonProperty("actualHeight")]
        public long? ActualHeight { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }
    }

    public class GuildImageInfoSrv : ImageInfoSrv
    {
    }

    public class BusinessImageInfoSrv : ImageInfoSrv
    {
    }
}

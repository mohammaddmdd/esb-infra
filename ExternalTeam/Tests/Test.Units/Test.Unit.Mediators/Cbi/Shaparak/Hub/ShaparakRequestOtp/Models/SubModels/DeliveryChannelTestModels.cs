using Newtonsoft.Json;
using System.ComponentModel;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models.SubModels
{
    public class DeliveryChannelTestResponse
    {
        [Description("دادههای اضافی کانال")]
        [JsonProperty("channelAdditionalData")]
        public string ChannelAdditionalData { get; set; }

        [Description("نوع کانال")]
        [JsonProperty("channelType")]
        public int ChannelType { get; set; }
    }
}

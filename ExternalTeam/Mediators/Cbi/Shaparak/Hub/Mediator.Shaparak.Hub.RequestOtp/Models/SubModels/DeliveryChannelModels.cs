using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Shaparak.Hub.RequestOtp.Models.SubModels
{
    public class DeliveryChannelResponse
    {
        [Description("دادههای اضافی کانال")]
        [JsonProperty("channelAdditionalData")]
        public string ChannelAdditionalData { get; set; }

        [Description("نوع کانال")]
        [JsonProperty("channelType")]
        public int? ChannelType { get; set; }
    }
    public class DeliveryChannelResult
    {
        public string ChannelAdditionalData { get; set; }
        public int? ChannelType { get; set; }

        internal static DeliveryChannelResult Create(DeliveryChannelResponse deliveryChannel)
        {
            if (deliveryChannel == null) 
                return null;

            return new DeliveryChannelResult
            {
                ChannelAdditionalData = deliveryChannel.ChannelAdditionalData,
                ChannelType = deliveryChannel.ChannelType
            };
        }
    }
}

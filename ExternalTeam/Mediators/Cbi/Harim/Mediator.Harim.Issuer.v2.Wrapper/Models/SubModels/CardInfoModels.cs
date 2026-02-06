using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Harim.Issuer.v2.Wrapper.Models.SubModels
{
    public class InputCardInfo
    {
        [Description("شماره کارت")]
        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("cvv2")]
        public string Cvv2 { get; set; }

        [JsonProperty("secondPin")]
        public string SecondPin { get; set; }
    }

    public class OutputCardInfo
    {
        [Description("شماره کارت")]
        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("cvv2")]
        public string Cvv2 { get; set; }

        [JsonProperty("secondPin")]
        public string SecondPin { get; set; }

        public static OutputCardInfo Set(InputCardInfo inputCardInfo)
        {
            if (inputCardInfo == null)
                return null;

            return new OutputCardInfo()
            {
                Pan = inputCardInfo.Pan,
                ExpireDate = string.Empty,
                Cvv2 = string.Empty,
                SecondPin = string.Empty
            };
        }
    }
}

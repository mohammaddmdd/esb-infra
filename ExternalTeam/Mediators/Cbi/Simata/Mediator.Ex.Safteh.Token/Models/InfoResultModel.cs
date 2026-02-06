using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.Token.Models
{
    public class InfoResult
    {
        [Description("رشته تولید شده توکن")]
        [JsonProperty("token")]
        public string Token { get; set; }

        [Description("مدت زمان باقیمانده تا انقضای توکن بر اساس ساعت")]
        [JsonProperty("ttl")]
        public int? Ttl { get; set; }

        [Description("زمان انقضای توکن بر اساس تاریخ و ساعت")]
        [JsonProperty("dto")]
        public string Dto { get; set; }
    }
}
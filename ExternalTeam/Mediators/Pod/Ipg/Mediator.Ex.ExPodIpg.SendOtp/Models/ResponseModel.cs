using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.PodIpg.SendOtp.Models
{
    public class Response
    {

        [Description("طول کد")]
        [JsonProperty("codeLength")]
        public long? CodeLength { get; set; }

        [Description("انقضا")]
        [JsonProperty("expires_in")]
        public long? ExpiresIn { get; set; }

        [Description("شناسه")]
        [JsonProperty("identity")]
        public string Identity { get; set; }

        [Description("ارسال_قبل")]
        [JsonProperty("sent_before")]
        public bool? SentBefore { get; set; }

        [Description("نوع")]
        [JsonProperty("type")]
        public string Type { get; set; }

        [Description("شناسه کاربر")]
        [JsonProperty("user_id")]
        public long? UserId { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}

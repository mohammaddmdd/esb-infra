using Newtonsoft.Json;
using System.ComponentModel;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Models.SubTestModels;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Models
{
    public class ResponseTest
    {
        [Description("کد اجرای موفق/ناموفق سرویس")]
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [Description("پیغام سرویس")]
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [Description("اطلاعات")]
        [JsonProperty("info")]
        public InfoResponseTest Info { get; set; }
    }
}

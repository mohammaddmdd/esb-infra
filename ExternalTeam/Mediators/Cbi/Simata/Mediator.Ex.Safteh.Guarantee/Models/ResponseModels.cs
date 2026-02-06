using Newtonsoft.Json;
using System.ComponentModel;
using Mediator.Ex.Safteh.Guarantee.Models.SubModels;

namespace Mediator.Ex.Safteh.Guarantee.Models
{
    public class Response
    {
        [Description("کد اجرای موفق/ناموفق سرویس")]
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [Description("پیغام سرویس")]
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [Description("اطلاعات")]
        [JsonProperty("info")]
        public InfoResponse Info { get; set; }
    }
}

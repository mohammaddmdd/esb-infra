using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.Token.Models
{
    public class Response
    {
        [Description("کد اجرای موفق /ناموفق سرویس")]
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [Description("پیغام سرویس")]
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [Description("اطلاعات توکن")]
        [JsonProperty("info")]
        public InfoResult Info { get; set; }
    }
}
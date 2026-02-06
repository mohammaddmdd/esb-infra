using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels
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
        public List<InfoResponse> Info { get; set; }
    }
}

using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Shaparak.Hub.RequestOtp.Models.SubModels
{
    public class Error
    {
        [Description("کد خطا")]
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [Description("شرح خطا")]
        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [Description("نام فیلد/ هویت")]
        [JsonProperty("referenceName")]
        public string ReferenceName { get; set; }

        [Description("مقدار منجر به خطا")]
        [JsonProperty("originalValue")]
        public string OriginalValue { get; set; }

        [Description("اطلاعات اضافی")]
        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
    }
}

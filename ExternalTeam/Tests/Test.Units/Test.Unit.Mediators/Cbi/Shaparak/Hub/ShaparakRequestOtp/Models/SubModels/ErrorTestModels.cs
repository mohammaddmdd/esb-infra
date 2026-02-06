using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models.SubModels
{
    public class ErrorTestResponse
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
    public class ErrorItemWithValueTest
    {
        public string Desc { get; set; }
        public int Code { get; set; }
        public string ParamName { get; set; }
        private string _paramPath;
        public string ParamPath
        {
            get => string.IsNullOrWhiteSpace(_paramPath) ? ParamName : _paramPath;
            set => _paramPath = value;
        }
        public List<object> Values { get; set; }
    }
}

using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Samat.EditTashilatNewTakmili
{
    public class EditTahsilatNewTakmiliRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("کد بانک")]
        public string bankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد شعبه")]
        public string shobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره پيگيری")]
        public string requestNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نام يکي از فيلدهای شيء")]
        public string fieldName { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("مقدار اول")]
        public string fieldNewValue1 { get; set; }
        public string fieldNewValue2 { get; set; }
    }

}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.EditTashilatNewAsli
{
    public class EditTashilatNewAsliRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("کد بانک")]
        public string bankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد شعبه")]
        public string shobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره درخواست")]
        public string requestNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نام فیلد")]
        public string fieldName { get; set; }
        public string fieldNewValue1 { get; set; }
        public string fieldNewValue2 { get; set; }
        public string fieldNewValue3 { get; set; }
    }
}

using System;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels
{
    public class ErrorItemWithValueTest
    {
        public string Desc { get; set; }
        public int Code { get; set; }
        public string ParamName { get; set; }
        public string ParamPath { get; set; }
        public List<object> Values { get; set; }
    }

    public class ResponseErrorTest
    {
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("referenceName")]
        public string ReferenceName { get; set; }

        [JsonProperty("originalValue")]
        public string OriginalValue { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
    }
}

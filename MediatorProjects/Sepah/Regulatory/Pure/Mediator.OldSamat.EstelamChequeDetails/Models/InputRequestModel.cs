using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.OldSamat.EstelamChequeDetails.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("نوع متقاضي")]
        public string customerType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد ملی")]
        public string IdentificationNumber { get; set; }
    }
}

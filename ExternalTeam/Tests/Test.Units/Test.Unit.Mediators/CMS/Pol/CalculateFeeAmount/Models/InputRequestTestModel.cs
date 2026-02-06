using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        public double Amount { get; set; }

        public string CustomerNumber { get; set; }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Models
{
    public class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> Guarantor { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<int> GuarantorPercent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }
    }
}

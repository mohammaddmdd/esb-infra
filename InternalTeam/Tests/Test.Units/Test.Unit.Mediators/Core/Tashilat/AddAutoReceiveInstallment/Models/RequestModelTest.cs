using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Models
{
    public class RequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<string> DepositNumbers { get; set; }
    }
}

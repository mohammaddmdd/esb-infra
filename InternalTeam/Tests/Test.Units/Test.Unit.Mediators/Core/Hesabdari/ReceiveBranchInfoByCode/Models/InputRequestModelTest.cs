using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Models
{
    
    public class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BranchCode { get; set; }
    }
}


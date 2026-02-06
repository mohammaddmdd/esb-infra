using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.AddAutoReceiveInstallment.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> DepositNumbers { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CurrentBranch { get; set; }
    }
}

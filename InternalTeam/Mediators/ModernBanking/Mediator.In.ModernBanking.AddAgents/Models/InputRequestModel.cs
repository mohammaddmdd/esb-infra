using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.AddAgents.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> AgentNationalCodes { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }
    }
}

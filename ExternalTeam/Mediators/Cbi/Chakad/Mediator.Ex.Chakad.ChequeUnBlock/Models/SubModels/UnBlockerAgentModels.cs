using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockerAgentInputRequest
    {
        [JsonProperty( Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class UnblockerAgentOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static UnblockerAgentOutputRequest Set(UnblockerAgentInputRequest unBlockerAgentInput)
        {
            if (unBlockerAgentInput == null) return null;

            return new UnblockerAgentOutputRequest
            {
                ShahabId = unBlockerAgentInput.ShahabId,
                IdCode = unBlockerAgentInput.IdCode,
                IdType = unBlockerAgentInput.IdType,
            };
        }
    }
}

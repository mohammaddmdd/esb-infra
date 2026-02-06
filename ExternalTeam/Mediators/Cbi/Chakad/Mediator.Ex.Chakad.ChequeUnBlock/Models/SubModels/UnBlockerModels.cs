using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockerInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class UnblockerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static UnblockerOutputRequest Set(UnblockerInputRequest unBlockerInput)
        {
            if (unBlockerInput == null) return null;

            return new UnblockerOutputRequest
            {
                ShahabId = unBlockerInput.ShahabId,
                IdCode = unBlockerInput.IdCode,
                IdType = unBlockerInput.IdType,
            };
        }
    }
}

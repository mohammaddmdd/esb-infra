using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.ChequeRefund.Models.SubModels
{
    public class InputRefunderAgent
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class OutputRefunderAgent
    {
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRefunderAgent Create(InputRefunderAgent refunderAgent)
        {
            if (refunderAgent is null)
                return null;

            return new OutputRefunderAgent
            {
                IdCode = refunderAgent.IdCode,
                IdType = refunderAgent.IdType
            };
        }
    }
}

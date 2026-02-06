using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.ChequeRefund.Models.SubModels
{
    public class InputRefunder
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class OutputRefunder
    {
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRefunder Create(InputRefunder refunder)
        {
            if (refunder is null)
                return null;

            return new OutputRefunder
            {
                IdCode = refunder.IdCode,
                IdType = refunder.IdType
            };
        }
    }
}

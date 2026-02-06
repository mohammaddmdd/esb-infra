using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.ChequeRefund.Models.SubModels
{
    public class InputHolder
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class OutputHolder
    {
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputHolder Create(InputHolder inputHolder)
        {
            if (inputHolder is null)
                return null;

            return new OutputHolder()
            {
                IdType = inputHolder.IdType,
                IdCode = inputHolder.IdCode
            };
        }
    }
}

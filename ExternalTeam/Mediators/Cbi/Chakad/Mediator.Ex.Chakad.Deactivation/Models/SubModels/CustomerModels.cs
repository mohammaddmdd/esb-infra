using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.Deactivation.Models.SubModels
{
    public class CustomerInputRequest
    {
        [JsonProperty("ShahabId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty("IdCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]

        public string IdCode { get; set; }

        [JsonProperty("IdType", Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class CustomerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static CustomerOutputRequest Set(CustomerInputRequest inputCustomer)
        {
            if (inputCustomer == null) return null;

            return new CustomerOutputRequest
            {
                ShahabId = inputCustomer.ShahabId,
                IdCode = inputCustomer.IdCode,
                IdType = inputCustomer.IdType,
            };
        }
    }
}

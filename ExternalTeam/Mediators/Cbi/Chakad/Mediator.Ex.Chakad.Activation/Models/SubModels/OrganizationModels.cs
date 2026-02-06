using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.Activation.Models.SubModels
{   
    public partial class OrganizationInputRequest: ICustomer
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

    public partial class OrganizationOutputRequest: ICustomer
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OrganizationOutputRequest Set(OrganizationInputRequest organizationInputRequest)
        {
            if (organizationInputRequest == null) return null;

            return new OrganizationOutputRequest
            {
                IdType = organizationInputRequest.IdType,
                IdCode = organizationInputRequest.IdCode,
                ShahabId = organizationInputRequest.ShahabId
            };
        }
    }
}

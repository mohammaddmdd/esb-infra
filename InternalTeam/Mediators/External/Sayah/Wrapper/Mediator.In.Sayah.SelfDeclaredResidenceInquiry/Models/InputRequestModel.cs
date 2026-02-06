using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Sayah.SelfDeclaredResidenceInquiry.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }
      
    }

    public class Customer
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string CustomerType { get; set; }
        public string NationalCd { get; set; }
        public string LegalId { get; set; }
        public string PostCode { get; set; }
    }
   
}

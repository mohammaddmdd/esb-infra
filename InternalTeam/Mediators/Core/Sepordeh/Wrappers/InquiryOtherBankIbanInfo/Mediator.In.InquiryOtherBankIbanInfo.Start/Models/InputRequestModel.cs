using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string Iban { get; set; }
        public string PaymentId { get; set; }
        public bool? IsGovernmentAccount { get; set; }
        public string ApplicantBicCode { get; set; }
        public string OriginalKey { get; set; }
        public string SecurityTicket { get; set; }
        public string Amount { get; set; }
    }
}

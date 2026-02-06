using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BillCharge.TransactionDetails.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Guid { get; set; }
        public string OriginalGuid { get; set; }
        public int? ProductId { get; set; }
        public string Sender { get; set; }

        public string OperatorId { get; set; }
        public string OperatorCode { get; set; }
        public string CompanyCode { get; set; }

    }
}

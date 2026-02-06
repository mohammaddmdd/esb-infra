using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.ExtendCardExpireDate.Models
{
    interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardPan { get; set; }

        public string ExpireDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FeePayType { get; set; }

        public bool ApplyFeeDiscount { get; set; }

        public double AppliedFeeAmount { get; set; }

        public string DiscountDesc { get; set; }

        public int DiscountCause { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public string MobileNumber { get; set; }

        public string ConfirmationCode { get; set; }

        public string Description { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }
}
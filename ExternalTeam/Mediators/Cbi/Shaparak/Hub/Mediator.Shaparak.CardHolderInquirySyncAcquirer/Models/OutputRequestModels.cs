using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Shared;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Helpers;

namespace Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("sourcePAN")]
        public string SourcePAN { get; set; }

        [JsonProperty("destinationPAN")]
        public string DestinationPAN { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("sourceAddress")]
        public string SourceAddress { get; set; }

        [JsonProperty("localization")]
        public LanguageEnum Localization { get; set; }

        [JsonProperty("acceptorCode")]
        public string AcceptorCode { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("terminalType")]
        public ShaparakTerminalType TerminalType { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, ShaparakTerminalType shaparakTerminalType)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                TrackingNumber = inputRequest.TransactionId,
                SourcePAN = inputRequest.CardId,
                DestinationPAN = inputRequest.DestinationPAN,
                Amount = inputRequest.Amount,
                ReferenceNumber = inputRequest.SpecialNumber,
                SourceAddress = inputRequest.SourceAddress,
                Localization = inputRequest.Localization.GetValueOrDefault(),
                AcceptorCode = inputRequest.AcceptorCode,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = shaparakTerminalType
            };
        }        
    }
}

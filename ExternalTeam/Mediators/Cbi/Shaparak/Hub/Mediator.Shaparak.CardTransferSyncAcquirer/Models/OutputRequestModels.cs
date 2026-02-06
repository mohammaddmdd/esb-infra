
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares.Enums;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Models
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

        [JsonProperty("pin")]
        public string Pin { get; set; }

        [JsonProperty("cvv2")]
        public string Cvv2 { get; set; }

        [JsonProperty("expiryDate")]
        public string ExpiryDate { get; set; }

        [JsonProperty("securityControl")]
        public int SecurityControl { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("approvalCode")]
        public string ApprovalCode { get; set; }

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

        public static OutputRequest Set(InputRequest model, ShaparakTerminalType mappedTerminalType)
        {
            if (model == null)
                return null;
            return new OutputRequest
            {
                TrackingNumber = model.TransactionId,
                SourcePAN = model.CardId,
                DestinationPAN = model.DestinationPAN,
                Amount = model.Amount,
                Pin = model.Pin,
                Cvv2 = model.Cvv2,
                ExpiryDate = model.ExpierDate,
                SecurityControl = model.SecurityControl,
                ReferenceNumber = model.SpecialNumber,
                SourceAddress = model.SourceAddress,
                Localization = model.Localization.GetValueOrDefault(),
                AcceptorCode = model.AcceptorCode,
                TerminalNumber = model.TerminalNumber,
                TerminalType = mappedTerminalType,
                ApprovalCode = model.ApprovalCode
            };
        }
    }
    public class TransferConfermationSyncOutputRequest
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string RegisterDate { get; set; }
        public string Amount { get; set; }

        public static TransferConfermationSyncOutputRequest Create(Response response)
        {
            if (response == null)
                return null;
            return new TransferConfermationSyncOutputRequest
            {
                Amount = response.Amount,
                ShaparakTID = response.TransactionId,
                RegisterDate = response.RegistrationDate
            };
        }
    }
}

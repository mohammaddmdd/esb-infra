using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;
using System.Linq;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("actionType")]
        public int ActionType { get; set; }

        [JsonProperty("mainPersonType")]
        public string MainPersonType { get; set; }

        [JsonProperty("mainNationalId")]
        public string MainNationalId { get; set; }

        [JsonProperty("agentPersonType")]
        public int? AgentPersonType { get; set; }

        [JsonProperty("agentNationalId")]
        public string AgentNationalId { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("paymentInstrumentType")]
        public int PaymentInstrumentType { get; set; }

        [JsonProperty("paymentInstrumentId")]
        public string PaymentInstrumentId { get; set; }

        [JsonProperty("signers")]
        public List<SignerOutputRequest> Signers { get; set; }

        [JsonProperty("localization")]
        public int Localization { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("accessAddress")]
        public string AccessAddress { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            var signers = inputRequest.Signers.Select(signer => SignerOutputRequest.Set(signer)).ToList();
            return new OutputRequest
            {
                TrackingNumber = inputRequest.TrackingNumber,
                ActionType = inputRequest.ActionType,
                MainPersonType = inputRequest.MainPersonType,
                MainNationalId = inputRequest.MainNationalId,
                AgentPersonType = inputRequest.AgentPersonType,
                AgentNationalId = inputRequest.AgentNationalId,
                Iban = inputRequest.Iban,
                Amount = inputRequest.Amount,
                PaymentInstrumentType = inputRequest.PaymentInstrumentType,
                PaymentInstrumentId = inputRequest.PaymentInstrumentId,
                Signers = signers,
                Localization = inputRequest.Localization,
                CellphoneNumber = inputRequest.CellphoneNumber,
                AccessAddress = inputRequest.AccessAddress,
            };
        }
    }
}

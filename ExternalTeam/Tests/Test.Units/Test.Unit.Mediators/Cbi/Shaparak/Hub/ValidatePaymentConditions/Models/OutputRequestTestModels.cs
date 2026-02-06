using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class OutputRequestTest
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
        public List<SignerOutputRequestTest> Signers { get; set; }

        [JsonProperty("localization")]
        public int Localization { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("accessAddress")]
        public string AccessAddress { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest, List<SignerOutputRequestTest> outputSigners)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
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
                Signers = outputSigners,
                Localization = inputRequest.Localization,
                CellphoneNumber = inputRequest.CellphoneNumber,
                AccessAddress = inputRequest.AccessAddress,
            };
        }
    }
}

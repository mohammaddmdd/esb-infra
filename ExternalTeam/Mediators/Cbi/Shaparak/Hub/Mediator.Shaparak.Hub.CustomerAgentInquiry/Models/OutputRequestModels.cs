using Newtonsoft.Json;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry.Models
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
        public int AgentPersonType { get; set; }

        [JsonProperty("agentNationalId")]
        public string AgentNationalId { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("localization")]
        public int Localization { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("accessAddress")]
        public string AccessAddress { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                TrackingNumber = inputRequest.TrackingNumber,
                AccessAddress = inputRequest.AccessAddress,
                ActionType = inputRequest.ActionType,
                AgentNationalId = inputRequest.AgentNationalId,
                AgentPersonType = inputRequest.AgentPersonType,
                Amount = inputRequest.Amount,
                CellphoneNumber = inputRequest.CellphoneNumber,
                Iban = inputRequest.Iban,
                Localization = inputRequest.Localization,
                MainNationalId = inputRequest.MainNationalId,
                MainPersonType = inputRequest.MainPersonType
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels
{
    public class HistoryResponse
    {
        [JsonProperty("macnaCode")]
        public string MacnaCode { get; set; }

        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("updated")]
        public string Updated { get; set; }

        [JsonProperty("cardType")]
        public long? CardType { get; set; }

        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("stateCode")]
        public long? StateCode { get; set; }

        [JsonProperty("stateDescription")]
        public string StateDescription { get; set; }

        [JsonProperty("messageCode")]
        public string MessageCode { get; set; }

        [JsonProperty("messageDescription")]
        public string MessageDescription { get; set; }

        [JsonProperty("paymentDue")]
        public string PaymentDue { get; set; }

        [JsonProperty("lineOfCredit")]
        public long? LineOfCredit { get; set; }

        [JsonProperty("usedCredit")]
        public long? UsedCredit { get; set; }

        [JsonProperty("debitPurchase")]
        public long? DebitPurchase { get; set; }

        [JsonProperty("debitInterest")]
        public long? DebitInterest { get; set; }

        [JsonProperty("debitSuspended")]
        public long? DebitSuspended { get; set; }

        [JsonProperty("debitPostponed")]
        public long? DebitPostponed { get; set; }

        [JsonProperty("debitDoubtful")]
        public long? DebitDoubtful { get; set; }

        [JsonProperty("debitPenalty")]
        public long? DebitPenalty { get; set; }
    }

    public class HistoryResult
    {
        public string MacnaCode { get; set; }

        public string IssueDate { get; set; }

        public string Updated { get; set; }

        public long? CardType { get; set; }

        public string Pan { get; set; }

        public string BankCode { get; set; }

        public string BankName { get; set; }

        public long? StateCode { get; set; }

        public string StateDescription { get; set; }

        public string MessageCode { get; set; }

        public string MessageDescription { get; set; }

        public string PaymentDue { get; set; }

        public long? LineOfCredit { get; set; }

        public long? UsedCredit { get; set; }

        public long? DebitPurchase { get; set; }

        public long? DebitInterest { get; set; }

        public long? DebitSuspended { get; set; }

        public long? DebitPostponed { get; set; }

        public long? DebitDoubtful { get; set; }

        public long? DebitPenalty { get; set; }

        public static HistoryResult Set(HistoryResponse response)
        {
            if (response is null) return null;

            return new HistoryResult
            {
                BankCode = response.BankCode,
                MessageCode = response.MessageCode,
                BankName = response.BankName,
                CardType = response.CardType,
                DebitDoubtful = response.DebitDoubtful,
                DebitSuspended = response.DebitSuspended,
                DebitInterest = response.DebitInterest,
                DebitPenalty = response.DebitPenalty,
                DebitPostponed = response.DebitPostponed,
                DebitPurchase = response.DebitPurchase,
                IssueDate = response.IssueDate,
                LineOfCredit = response.LineOfCredit,
                MacnaCode = response.MacnaCode,
                MessageDescription = response.MessageDescription,
                Pan = response.Pan,
                PaymentDue = response.PaymentDue,
                StateCode = response.StateCode,
                StateDescription = response.StateDescription,
                Updated = response.Updated,
                UsedCredit = response.UsedCredit
            };
        }
    }
}

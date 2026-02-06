namespace Mediator.IPG.ChargeCard.Aggregator.Models.SubModels
{
    public class ResultDataChargeCardResponse
    {
        public string TransactionId { get; set; }
        public string UnqReferenceNumber { get; set; }
        public long ReferenceNumber { get; set; }
        public long? SeqNumber { get; set; }
        public string TransactionDate { get; set; }
        public string InstallationNumber { get; set; }
        public string ShivaCode { get; set; }
        public string CardPin { get; set; }
        public string CardSerial { get; set; }
        public decimal? CardRealAmount { get; set; }
    }

    public class ResultDataChargeCard
    {
        public string TransactionId { get; set; }
        public string UnqReferenceNumber { get; set; }
        public long ReferenceNumber { get; set; }
        public long? SeqNumber { get; set; }
        public string TransactionDate { get; set; }
        public string InstallationNumber { get; set; }
        public string ShivaCode { get; set; }
        public string CardPin { get; set; }
        public string CardSerial { get; set; }
        public decimal? CardRealAmount { get; set; }

        public static ResultDataChargeCard Set(ResultDataChargeCardResponse response)
        {
            if (response is null) return null;

            return new ResultDataChargeCard
            {
                TransactionId = response.TransactionId,
                ReferenceNumber = response.ReferenceNumber,
                UnqReferenceNumber = response.UnqReferenceNumber,
                SeqNumber= response.SeqNumber,
                TransactionDate = response.TransactionDate,
                ShivaCode = response.ShivaCode,
                CardPin = response.CardPin,
                CardSerial = response.CardSerial,
                CardRealAmount = response.CardRealAmount
            };
        }
    }
}

namespace Mediator.IPG.Result.Models.SubModels
{
    public class CardInfoResponseResultData
    {
        public long? RefNumber { get; set; }

        public string TransDate { get; set; }

        public long? SeqNumber { get; set; }

        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string Name { get; set; }

        public string ShivaCode { get; set; }
    }

    public class TransferResponseResultData
    {
        public long? RefNumber { get; set; }

        public string TransDate { get; set; }

        public long? SeqNumber { get; set; }

        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string ShivaCode { get; set; }
    }

    public class CardAuthenticateResponseResultData
    {
        public long? RefNumber { get; set; }

        public long? SeqNumber { get; set; }

        public string TransDate { get; set; }        
    }
}

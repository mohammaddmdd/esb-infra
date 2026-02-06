namespace Fanap.IPG.Common.Models.Payment
{
    public class TransferCardToCardInputModel : BaseTransaction
    {
        public string DestinationCardNumber { get; set; }
        public string ClientMobileNumber { get; set; }
        public int ClientData { get; set; }
        public long AuthorizeRefNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
        public string SepahTransactionId { get; set; }
    }
}

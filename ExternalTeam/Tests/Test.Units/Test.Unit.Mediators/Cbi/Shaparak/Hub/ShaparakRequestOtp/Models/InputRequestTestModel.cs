namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models
{
    public class InputRequestTest
    {
        public string TrackingNumber { get; set; }
        public string CardId { get; set; }
        public string SourcePAN { get; set; }
        public string DestinationPAN { get; set; }
        public long Amount { get; set; }
        public int TransactionType { get; set; }
        public string AcceptorCode { get; set; }
        public string AcceptorName { get; set; }
        public string TerminalNumber { get; set; }
        public int TerminalType { get; set; }
        public string ApprovalCode { get; set; }
        public string RefrenceNumber { get; set; }
        public int? SeqNumber { get; set; }
        public string AccessAddress { get; set; }
        public string Iin { get; set; }
    }
}

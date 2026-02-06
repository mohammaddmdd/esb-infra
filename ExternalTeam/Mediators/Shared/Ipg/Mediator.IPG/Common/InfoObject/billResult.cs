namespace Fanap.IPG.Common.InfoObject
{
    public class billResult
    {
        public int ID { get; set; }
        public string billID { get; set; }
        public string paymentID { get; set; }
        public bool result { get; set; }
        public string message { get; set; }
        public int traceNumber { get; set; }
        public long referenceNumber { get; set; }
        public string transactionDate { get; set; }
        public long unqReferenceNumber { get; set; }
    }
}

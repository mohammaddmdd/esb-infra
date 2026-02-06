namespace Mediator.FanapPayment.ChargePurchase.Start
{
    internal class RequestModel
    {
        public string InvoiceId { get; set; }
        public string ReferenceNumber { get; set; }
        public string DestMobileNumber { get; set; }
        public string OtherParams { get; set; }
        public string Amount { get; set; }
        public string ProductCode { get; set; }
        public string SourceMobileNumber { get; set; }
        public string Username { get; set; }
        public string CardNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string Sign { get; set; }
        public Merchant Merchant { get; set; }
    }

    internal class Merchant
    {
        public string MerchantCode { get; set; }
        public string CategoryCode { get; set; }
        public string TerminalType { get; set; }
        public string TerminalTypeName { get; set; }
        public string TerminalCode { get; set; }
        public string Ip { get; set; }
    }

    internal class OtherParams
    {
        public string NationalCode { get; set; }
    }

}

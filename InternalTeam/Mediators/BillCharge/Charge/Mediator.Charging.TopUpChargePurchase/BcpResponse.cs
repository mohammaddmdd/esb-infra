namespace Mediator.Charging.TopUpChargePurchase
{
    internal class BcpResponse
    {
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string ChargeType { get; set; }
        public string Amount { get; set; }
        public string PAN { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string Guid { get; set; }
        public string TerminalType { get; set; }
    }
}
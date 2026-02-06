namespace Mediator.Charging.PurchaseTransaction
{
    public class ResponseModel
    {
        public string SerialNum { get; set; }
        public string Pin { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
        public string TerminalId { get; set; }
    }
}

namespace Mediator.BillCharge.Purchase
{
    public interface IResponseBody { }

    public class PurchaseResponse : IResponseBody
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string Amount { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string Period { get; set; }
        public string OrganizationType { get; set; }
        public string FileNumber { get; set; }
        public string CompanyCode { get; set; }
        public string PAN { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string TerminalType { get; set; }
        public string ReceivedDt { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
        public string TerminalId { get; set; }
    }
}
namespace Mediator.BillCharge.Inquiry
{
    public interface IResponseBody { }

    public class InquiryResponse : IResponseBody
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string CompanyName { get; set; }
        public string Amount { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string Period { get; set; }
        public string CompanyNameEn { get; set; }
        public string OrganizationType { get; set; }
        public string FileNumber { get; set; }
        public string CompanyCode { get; set; }
        public string PAN { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string TerminalType { get; set; }
        public string ReceivedDt { get; set; }
        // 
        public string Result { get; set; }
        public string PaymentInfos { get; set; }
        public string RegionIndex { get; set; }
        public string BranchIndex { get; set; }
        public string InsuredNameFamily { get; set; }
        public string HolderNameFamily { get; set; }
        public string ReferenceNumber { get; set; }
        public string InstallmentDueDate { get; set; }
        public string InstallmentNo { get; set; }
        public string InstallmentAmount { get; set; }
        public string PolicyNumber { get; set; }
    }
}
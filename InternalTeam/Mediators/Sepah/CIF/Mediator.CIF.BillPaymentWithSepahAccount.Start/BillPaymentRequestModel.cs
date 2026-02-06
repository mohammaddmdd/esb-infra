
namespace Mediator.CIF.BillPaymentWithSepahAccount.Start
{
    public class BillPaymentRequestModel
    {
        public string TransactionId { get; set; }
        public string PaymentId { get; set; }
        public string BillId { get; set; }
        public long Amount { get; set; }
        public string DepositNumber { get; set; }
        public string PAN { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string BranchIndex { get; set; }
        public string RegionIndex { get; set; }
        public string TerminalType { get; set; }
    }
}

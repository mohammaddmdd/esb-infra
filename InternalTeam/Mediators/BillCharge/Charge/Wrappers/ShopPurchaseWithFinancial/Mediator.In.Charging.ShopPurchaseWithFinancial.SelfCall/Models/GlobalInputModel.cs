namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public class GlobalInputRequestModel
    {
        public string TransactionId { get; set; }
        public string ClientGuid { get; set; }
        public int? OperatorId { get; set; }
        public string PAN { get; set; }
        public int ChargeType { get; set; }
        public int Amount { get; set; }
        public string MobileNumber { get; set; }
        public string ChargeMobileNumber { get; set; }
        public string NationalCode { get; set; }
        public int CompanyCode { get; set; }
        public string Desc { get; set; }
        public int TopUpType { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string BranchIndex { get; set; }
        public string RegionIndex { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string TerminalType { get; set; }
        public string TerminalCode { get; set; }
        public string TerminalId { get; set; }
    }
}

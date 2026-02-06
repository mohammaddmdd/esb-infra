namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

public class DocumentItem
{
    public bool? IsDeptor { get; set; }
    public bool? IsDebtor { get; set; }
    public string AccountNumber { get; set; }
    public string DocumentItemType { get; set; }
    public string BranchCode { get; set; }
    public decimal Amount { get; set; }
    public string Comment { get; set; }
    public string PersonnelCode { get; set; }
    public string BillNumber { get; set; }
    public string ItemSOC { get; set; }
    public string IsoCode { get; set; }
    public string SecondaryBillSerialNumber { get; set; }
    public string TransactionFirstName { get; set; }
    public string TransactionLastName { get; set; }
    public string SrcDepositNumber { get; set; }
    public string DestDepositNumber { get; set; }
    public string SideName { get; set; }
    public string SequenceCounter { get; set; }
    public string RRN { get; set; }
    public string AcquireBankId { get; set; }
    public string AcquireBankCode { get; set; }
    public string AcquireBankName { get; set; }
    public string GateType { get; set; }
    public List<IssueDocDetail> ItemUserMetaData { get; set; }
    public List<IssueDocDetail> SystemMetaData { get; set; }
    public List<string> CustomerNumbers { get; set; }
    public string WithdrawalTool { get; set; }
}

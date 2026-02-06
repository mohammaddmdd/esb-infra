namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

public class Creditor
{
    public readonly string IsDebtor = "false";

    public string DestinationAccount { get; set; }

    public long DestinationAmount { get; set; }

    public string DestinationComment { get; set; }

    public string DestinationSerialNumber { get; set; }

    public string DocumentItemType { get; set; }

    public string DocumentItemTypeName { get; set; }

    public string BranchCode { get; set; }

    public string PersonnelCode { get; set; }

    public List<IssueDocDetail> SystemMetaData { get; set; }
}

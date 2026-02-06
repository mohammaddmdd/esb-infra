using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.ShowLastChequeState.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO")]
    public class ChequeSearchReturnVO:GeneralVO {
	[XmlElement(ElementName = "type")]
    public string Type { get; set; }
    [XmlElement(ElementName = "chequeNumber")]
    public string ChequeNumber { get; set; }
    [XmlElement(ElementName = "seri")]
    public string Seri { get; set; }
    [XmlElement(ElementName = "serial")]
    public string Serial { get; set; }
    [XmlElement(ElementName = "chequeAmount")]
    public string ChequeAmount { get; set; }
    [XmlElement(ElementName = "settlementAmount")]
    public string SettlementAmount { get; set; }
    [XmlElement(ElementName = "chequeDate")]
    public string ChequeDate { get; set; }
    [XmlElement(ElementName = "state")]
    public string State { get; set; }
    [XmlElement(ElementName = "ownerBankCode")]
    public string OwnerBankCode { get; set; }
    [XmlElement(ElementName = "ownerBankName")]
    public string OwnerBankName { get; set; }
    [XmlElement(ElementName = "ownerBranchCode")]
    public string OwnerBranchCode { get; set; }
    [XmlElement(ElementName = "ownerBranchName")]
    public string OwnerBranchName { get; set; }
    [XmlElement(ElementName = "acquireBankName")]
    public string AcquireBankName { get; set; }
    [XmlElement(ElementName = "acquireBankCode")]
    public string AcquireBankCode { get; set; }
    [XmlElement(ElementName = "settlementDate")]
    public string SettlementDate { get; set; }
    [XmlElement(ElementName = "chequeDepositDate")]
    public string ChequeDepositDate { get; set; }
    [XmlElement(ElementName = "committedDepositNumber")]
    public string CommittedDepositNumber { get; set; }
    [XmlElement(ElementName = "committedDepositTitle")]
    public string CommittedDepositTitle { get; set; }
    [XmlElement(ElementName = "payeeDepositNumber")]
    public string PayeeDepositNumber { get; set; }
    [XmlElement(ElementName = "payeeDepositTitle")]
    public string PayeeDepositTitle { get; set; }
    [XmlElement(ElementName = "printedDate")]
    public string PrintedDate { get; set; }
    [XmlElement(ElementName = "printedAmount")]
    public string PrintedAmount { get; set; }
    [XmlElement(ElementName = "transferMoneyBillNumber")]
    public string TransferMoneyBillNumber { get; set; }
    [XmlElement(ElementName = "isBlocked")]
    public string IsBlocked { get; set; }
    [XmlElement(ElementName = "isResolvedNegative")]
    public string IsResolvedNegative { get; set; }
    [XmlElement(ElementName = "sayadSerialNumber")]
    public string SayadSerialNumber { get; set; }
    [XmlElement(ElementName = "isSingle")]
    public string IsSingle { get; set; }
    [XmlElement(ElementName = "firstBounceDate")]
    public string FirstBounceDate { get; set; }
    [XmlElement(ElementName = "chequeMediaType")]
    public string ChequeMediaType { get; set; }
    [XmlElement(ElementName = "isPichakCheque")]
    public string IsPichakCheque { get; set; }
    [XmlElement(ElementName = "bounceReason")]
    public string BounceReason { get; set; }
    [XmlElement(ElementName = "isBouncedBefore")]
    public string IsBouncedBefore { get; set; }
    [XmlElement(ElementName = "currency")]
    public string Currency { get; set; }
    
}

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
    [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeSearchReturnVO")]
    public List<ChequeSearchReturnVO> ChequeSearchReturnVO { get; set; }
}
}

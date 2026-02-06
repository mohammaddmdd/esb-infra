using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.SepahWebServiceGate.GetAccountTransactionByCount
{

    [System.Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class list
    {
        [XmlElement("com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
        public ViewDepositTransactionsInfoVO[] ViewDepositTransactionsInfoVOList { get; set; }
    }

    [System.Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class ViewDepositTransactionsInfoVO : GeneralVO
    {
        public string accountNumber { get; set; }
        public string balanceAmount { get; set; }
        public string bes { get; set; }
        [XmlIgnore()]
        public bool besSpecified { get; set; }
        public string bed { get; set; }
        [XmlIgnore()]
        public bool bedSpecified { get; set; }
        public string transactionDate { get; set; }
        public string transactionTime { get; set; }
        public string transactionDescriptionCode { get; set; }
        public string sideNationalCode { get; set; }
        public string docNumber { get; set; }
        public string operatorCode { get; set; }
        public string specialNumber { get; set; }
    }
}
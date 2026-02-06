using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;

namespace Mediator.CI.IntlAccMoneyXferReq
{
    [System.Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class list
    {
        /// <remarks/>
        [XmlElement("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public ViewDepositTransactionsInfoVO[] ViewDepositTransactionsInfoVOList { get; set; }
    }
    /// <remarks/>
    [System.Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class ViewDepositTransactionsInfoVO : GeneralVO
    {
        public string depositNumber { get; set; }
        public string depositIBAN { get; set; }
        public long currentAmount { get; set; }
        public long currentWithdrawableAmount { get; set; }
    }
}

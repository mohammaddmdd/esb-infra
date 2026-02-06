using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.DepositIssue
{
    [XmlRoot]
    public class Response
    {
        [XmlElement("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }

    [XmlType("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO : GeneralVO
    {
        public string depositNumber { get; set; }
        public string depositIBAN { get; set; }
        public string currentAmount { get; set; }
        public string currentWithdrawableAmount { get; set; }
        public List<TransferMoneyReturnVO> innerTransferMoneyReturns { get; set; }
    }
}

using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.BachDepositsAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositRemainingInfoResultVO")]
    public class ResponseModel
    {

        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }

        [XmlElement(ElementName = "currentWithdrawAmount")]
        public string CurrentWithdrawAmount { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public int TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public object OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public int ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    }
